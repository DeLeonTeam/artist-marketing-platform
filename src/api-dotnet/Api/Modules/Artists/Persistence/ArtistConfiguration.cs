using Api.Modules.Artists.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Api.Modules.Artists.Persistence;

public sealed class ArtistConfiguration : IEntityTypeConfiguration<Artist>
{
    public void Configure(EntityTypeBuilder<Artist> builder)
    {
        builder.ToTable("artists", table =>
            table.HasCheckConstraint("CK_artists_slug_normalized", "slug = lower(slug)"));

        builder.HasKey(artist => artist.Id);
        builder.Property(artist => artist.Name).HasMaxLength(200).IsRequired();
        builder.Property(artist => artist.Slug).HasMaxLength(200).IsRequired();
        builder.HasIndex(artist => artist.Slug).IsUnique();
        builder.Property(artist => artist.Bio).HasMaxLength(2000);
        builder.Property(artist => artist.AvatarUrl).HasMaxLength(2048);
        builder.Property(artist => artist.ThemeJson)
            .HasColumnType("jsonb")
            .HasDefaultValueSql("'{}'::jsonb");
        builder.Property(artist => artist.DspIdsJson)
            .HasColumnType("jsonb")
            .HasDefaultValueSql("'{}'::jsonb");
        builder.Property(artist => artist.CreatedAt)
            .HasDefaultValueSql("CURRENT_TIMESTAMP");
    }
}
