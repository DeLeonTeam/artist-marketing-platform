namespace Api.Modules.Identity.Domain;

public sealed class User
{
    private string _email = string.Empty;

    public Guid Id { get; set; }
    public required string Email
    {
        get => _email;
        set => _email = value.Trim().ToLowerInvariant();
    }
    public string? PasswordHash { get; set; }
    public required string DisplayName { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public ICollection<ArtistMembership> Memberships { get; set; } = [];
}
