using Api.Modules.Artists.Domain;
using Api.Modules.Identity.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Api.Modules.Identity.Persistence;

public sealed class ArtistMembershipAuditEntryConfiguration :
    IEntityTypeConfiguration<ArtistMembershipAuditEntry>
{
    public void Configure(EntityTypeBuilder<ArtistMembershipAuditEntry> builder)
    {
        builder.ToTable("artist_membership_audit_log", table =>
        {
            table.HasCheckConstraint(
                "CK_artist_membership_audit_log_old_role",
                "old_role IS NULL OR old_role IN ('Owner', 'Admin', 'Editor', 'Viewer')");
            table.HasCheckConstraint(
                "CK_artist_membership_audit_log_new_role",
                "new_role IS NULL OR new_role IN ('Owner', 'Admin', 'Editor', 'Viewer')");
            table.HasCheckConstraint(
                "CK_artist_membership_audit_log_old_status",
                "old_status IS NULL OR old_status IN ('Pending', 'Active', 'Revoked')");
            table.HasCheckConstraint(
                "CK_artist_membership_audit_log_new_status",
                "new_status IS NULL OR new_status IN ('Pending', 'Active', 'Revoked')");
        });
        builder.HasKey(entry => entry.Id);
        builder.Property(entry => entry.Action).HasMaxLength(100).IsRequired();
        builder.Property(entry => entry.OldRole).HasConversion<string>().HasMaxLength(16);
        builder.Property(entry => entry.NewRole).HasConversion<string>().HasMaxLength(16);
        builder.Property(entry => entry.OldStatus).HasConversion<string>().HasMaxLength(16);
        builder.Property(entry => entry.NewStatus).HasConversion<string>().HasMaxLength(16);
        builder.Property(entry => entry.OccurredAt)
            .HasDefaultValueSql("CURRENT_TIMESTAMP");
        builder.HasIndex(entry => entry.ArtistId);
        builder.HasIndex(entry => entry.MembershipId);

        builder.HasOne<Artist>()
            .WithMany()
            .HasForeignKey(entry => entry.ArtistId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<ArtistMembership>()
            .WithMany()
            .HasForeignKey(entry => entry.MembershipId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<User>()
            .WithMany()
            .HasForeignKey(entry => entry.ActorUserId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
