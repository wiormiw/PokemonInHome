using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PokemonInHome.Domain.Players;
using PokemonInHome.Domain.Sightings;

namespace PokemonInHome.Infrastructure.Persistence.Configurations;

internal sealed class SightingImportConfiguration : IEntityTypeConfiguration<SightingImport>
{
    public void Configure(EntityTypeBuilder<SightingImport> builder)
    {
        builder.ToTable("sighting_imports");
        builder.Property(import => import.Id).ValueGeneratedNever();
        builder.Property(import => import.State).HasConversion<string>().HasMaxLength(10);
        builder.Property(import => import.Hash).HasMaxLength(SightingImport.HashLength);
        builder.HasOne<Player>().WithMany().HasForeignKey(import => import.UploaderId);
        // The same content is imported one time, also after a double tap.
        builder.HasIndex(import => import.Hash).IsUnique();
        builder.HasIndex(import => import.CreatedAt).HasFilter("state = 'Running'");
    }
}
