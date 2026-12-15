using Api.Modules.Identity.Domain;

namespace Api.Modules.Artists.Domain;

public sealed class Artist
{
    private string _slug = string.Empty;

    public Guid Id { get; set; }
    public required string Name { get; set; }
    public required string Slug
    {
        get => _slug;
        set => _slug = value.Trim().ToLowerInvariant();
    }
    public string? Bio { get; set; }
    public string? AvatarUrl { get; set; }
    public string ThemeJson { get; set; } = "{}";
    public string DspIdsJson { get; set; } = "{}";
    public DateTimeOffset CreatedAt { get; set; }
    public ICollection<ArtistMembership> Memberships { get; set; } = [];
}
