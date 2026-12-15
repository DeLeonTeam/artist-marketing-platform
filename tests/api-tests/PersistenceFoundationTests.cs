using Api.Modules.Artists.Domain;
using Api.Modules.Identity.Domain;
using Api.Tests.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace Api.Tests;

[Collection(PostgresCollection.Name)]
public sealed class PersistenceFoundationTests(PostgresFixture fixture)
{
    [Fact]
    public async Task Migrations_CreateExpectedFoundationTables()
    {
        await using var dbContext = fixture.CreateDbContext();

        Assert.Empty(await dbContext.Database.GetPendingMigrationsAsync());

        await using var connection = (NpgsqlConnection)dbContext.Database.GetDbConnection();
        await connection.OpenAsync();
        await using var command = new NpgsqlCommand(
            """
            SELECT table_name
            FROM information_schema.tables
            WHERE table_schema = 'public'
              AND table_name IN (
                'users',
                'artists',
                'artist_members',
                'artist_membership_audit_log')
            """,
            connection);
        await using var reader = await command.ExecuteReaderAsync();
        var tables = new List<string>();
        while (await reader.ReadAsync())
        {
            tables.Add(reader.GetString(0));
        }

        Assert.Equal(
            ["artist_members", "artist_membership_audit_log", "artists", "users"],
            tables.Order().ToArray());
    }

    [Fact]
    public async Task CoreEntities_RoundTrip()
    {
        var user = CreateUser("roundtrip");
        var artist = CreateArtist("roundtrip");
        var membership = CreateMembership(artist, user);

        await using (var dbContext = fixture.CreateDbContext())
        {
            dbContext.AddRange(user, artist, membership);
            await dbContext.SaveChangesAsync();
        }

        await using var verificationContext = fixture.CreateDbContext();
        var persisted = await verificationContext.ArtistMemberships
            .AsNoTracking()
            .Include(item => item.User)
            .Include(item => item.Artist)
            .SingleAsync(item => item.Id == membership.Id);

        Assert.Equal(user.Email, persisted.User.Email);
        Assert.Equal(artist.Slug, persisted.Artist.Slug);
        Assert.Equal(ArtistRole.Owner, persisted.Role);
        Assert.Equal(ArtistMembershipStatus.Active, persisted.Status);
    }

    [Fact]
    public async Task DuplicateArtistUserMembership_IsRejected()
    {
        var user = CreateUser("duplicate");
        var artist = CreateArtist("duplicate");

        await using var dbContext = fixture.CreateDbContext();
        dbContext.AddRange(user, artist, CreateMembership(artist, user));
        await dbContext.SaveChangesAsync();

        dbContext.ArtistMemberships.Add(CreateMembership(artist, user));
        await Assert.ThrowsAsync<DbUpdateException>(() => dbContext.SaveChangesAsync());
    }

    [Fact]
    public async Task MembershipWithUnknownArtist_IsRejected()
    {
        var user = CreateUser("orphan");
        var unknownArtistId = Guid.NewGuid();
        var membership = new ArtistMembership
        {
            Id = Guid.NewGuid(),
            ArtistId = unknownArtistId,
            UserId = user.Id,
            Role = ArtistRole.Viewer,
            Status = ArtistMembershipStatus.Pending
        };

        await using var dbContext = fixture.CreateDbContext();
        dbContext.Add(user);
        dbContext.ArtistMemberships.Add(membership);

        await Assert.ThrowsAsync<DbUpdateException>(() => dbContext.SaveChangesAsync());
    }

    [Fact]
    public async Task MembershipQueries_AreIsolatedByArtistId()
    {
        var userA = CreateUser("tenant-a");
        var userB = CreateUser("tenant-b");
        var artistA = CreateArtist("tenant-a");
        var artistB = CreateArtist("tenant-b");

        await using (var dbContext = fixture.CreateDbContext())
        {
            dbContext.AddRange(
                userA,
                userB,
                artistA,
                artistB,
                CreateMembership(artistA, userA),
                CreateMembership(artistB, userB));
            await dbContext.SaveChangesAsync();
        }

        await using var verificationContext = fixture.CreateDbContext();
        var artistBMemberships = await verificationContext.ArtistMemberships
            .AsNoTracking()
            .Where(membership => membership.ArtistId == artistB.Id)
            .Select(membership => membership.UserId)
            .ToListAsync();

        Assert.Equal([userB.Id], artistBMemberships);
        Assert.DoesNotContain(userA.Id, artistBMemberships);
    }

    [Fact]
    public async Task AuditEntries_CannotBeUpdatedOrDeleted()
    {
        var user = CreateUser("audit");
        var artist = CreateArtist("audit");
        var membership = CreateMembership(artist, user);
        var auditEntry = new ArtistMembershipAuditEntry
        {
            Id = Guid.NewGuid(),
            ArtistId = artist.Id,
            MembershipId = membership.Id,
            ActorUserId = user.Id,
            Action = "Created",
            NewRole = ArtistRole.Owner,
            NewStatus = ArtistMembershipStatus.Active
        };

        await using (var setupContext = fixture.CreateDbContext())
        {
            setupContext.AddRange(user, artist, membership, auditEntry);
            await setupContext.SaveChangesAsync();
        }

        await using (var guardContext = fixture.CreateDbContext())
        {
            var trackedEntry = await guardContext.ArtistMembershipAuditEntries
                .SingleAsync(entry => entry.Id == auditEntry.Id);
            trackedEntry.Action = "Changed";

            var exception = await Assert.ThrowsAsync<InvalidOperationException>(
                () => guardContext.SaveChangesAsync());
            Assert.Contains("append-only", exception.Message);
        }

        await using var triggerContext = fixture.CreateDbContext();
        await Assert.ThrowsAsync<PostgresException>(() =>
            triggerContext.Database.ExecuteSqlInterpolatedAsync(
                $"UPDATE artist_membership_audit_log SET action = 'Changed' WHERE id = {auditEntry.Id}"));
        await Assert.ThrowsAsync<PostgresException>(() =>
            triggerContext.Database.ExecuteSqlInterpolatedAsync(
                $"DELETE FROM artist_membership_audit_log WHERE id = {auditEntry.Id}"));
    }

    private static User CreateUser(string suffix) => new()
    {
        Id = Guid.NewGuid(),
        Email = $"{suffix}-{Guid.NewGuid():N}@example.com",
        DisplayName = suffix
    };

    private static Artist CreateArtist(string suffix) => new()
    {
        Id = Guid.NewGuid(),
        Name = suffix,
        Slug = $"{suffix}-{Guid.NewGuid():N}"
    };

    private static ArtistMembership CreateMembership(Artist artist, User user) => new()
    {
        Id = Guid.NewGuid(),
        ArtistId = artist.Id,
        UserId = user.Id,
        Artist = artist,
        User = user,
        Role = ArtistRole.Owner,
        Status = ArtistMembershipStatus.Active
    };
}
