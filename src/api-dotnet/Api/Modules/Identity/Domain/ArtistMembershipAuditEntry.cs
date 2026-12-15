namespace Api.Modules.Identity.Domain;

public sealed class ArtistMembershipAuditEntry
{
    public Guid Id { get; set; }
    public Guid ArtistId { get; set; }
    public Guid MembershipId { get; set; }
    public Guid? ActorUserId { get; set; }
    public required string Action { get; set; }
    public ArtistRole? OldRole { get; set; }
    public ArtistRole? NewRole { get; set; }
    public ArtistMembershipStatus? OldStatus { get; set; }
    public ArtistMembershipStatus? NewStatus { get; set; }
    public DateTimeOffset OccurredAt { get; set; }
}
