using Api.Modules.Artists.Domain;
using Api.Modules.Identity.Domain;

namespace Api.Tests;

public sealed class DomainModelTests
{
    [Fact]
    public void UserEmail_IsTrimmedAndNormalized()
    {
        var user = new User
        {
            Id = Guid.NewGuid(),
            Email = "  Artist@Example.COM ",
            DisplayName = "Artist"
        };

        Assert.Equal("artist@example.com", user.Email);
    }

    [Fact]
    public void ArtistSlug_IsTrimmedAndNormalized()
    {
        var artist = new Artist
        {
            Id = Guid.NewGuid(),
            Name = "Artist",
            Slug = "  My-Artist  "
        };

        Assert.Equal("my-artist", artist.Slug);
    }
}
