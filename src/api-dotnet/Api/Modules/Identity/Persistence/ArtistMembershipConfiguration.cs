using Api.Modules.Identity.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Api.Modules.Identity.Persistence;

public sealed class ArtistMembershipConfiguration :
    IEntityTypeConfiguration<ArtistMembership>
{
    public void Configure(EntityTypeBuilder<ArtistMembership> builder)
    {
        builder.ToTable("artist_members", table =>
        {
            table.HasCheckConstraint(
                "CK_artist_members_role",
                "role IN ('Owner', 'Admin', 'Editor', 'Viewer')");
            table.HasCheckConstraint(
                "CK_artist_members_status",
                "status IN ('Pending', 'Active', 'Revoked')");
        });

        builder.HasKey(membership => membership.Id);
        builder.Property(membership => membership.Role)
            .HasConversion<string>()
            .HasMaxLength(16);
        builder.Property(membership => membership.Status)
            .HasConversion<string>()
            .HasMaxLength(16);
        builder.Property(membership => membership.CreatedAt)
            .HasDefaultValueSql("CURRENT_TIMESTAMP");
        builder.HasIndex(membership => membership.ArtistId);
        builder.HasIndex(membership => new { membership.ArtistId, membership.UserId })
            .IsUnique();

        builder.HasOne(membership => membership.Artist)
            .WithMany(artist => artist.Memberships)
            .HasForeignKey(membership => membership.ArtistId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(membership => membership.User)
            .WithMany(user => user.Memberships)
            .HasForeignKey(membership => membership.UserId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(membership => membership.InvitedByUser)
            .WithMany()
            .HasForeignKey(membership => membership.InvitedBy)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
