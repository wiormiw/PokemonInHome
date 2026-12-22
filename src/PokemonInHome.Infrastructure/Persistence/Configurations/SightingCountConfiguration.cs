using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PokemonInHome.Domain.Sightings;

namespace PokemonInHome.Infrastructure.Persistence.Configurations;

internal sealed class SightingCountConfiguration : IEntityTypeConfiguration<SightingCount>
{
    public void Configure(EntityTypeBuilder<SightingCount> builder)
    {
        builder.ToTable("sighting_counts");
        builder.HasKey(one => one.SpeciesId);
        builder.Property(one => one.SpeciesId).ValueGeneratedNever();
    }
}
