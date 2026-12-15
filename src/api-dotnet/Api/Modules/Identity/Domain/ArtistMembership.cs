using Api.Modules.Artists.Domain;

namespace Api.Modules.Identity.Domain;

public sealed class ArtistMembership
{
    public Guid Id { get; set; }
    public Guid ArtistId { get; set; }
    public Guid UserId { get; set; }
    public ArtistRole Role { get; set; }
    public ArtistMembershipStatus Status { get; set; }
    public Guid? InvitedBy { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public Artist Artist { get; set; } = null!;
    public User User { get; set; } = null!;
    public User? InvitedByUser { get; set; }
}
