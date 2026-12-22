using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PokemonInHome.Infrastructure.Sightings;

namespace PokemonInHome.Infrastructure.Persistence.Configurations;

/// <summary>No foreign keys and no other index: each one costs time for every row, and the import already knows that the values are right.</summary>
internal sealed class SightingRowConfiguration : IEntityTypeConfiguration<SightingRow>
{
    public void Configure(EntityTypeBuilder<SightingRow> builder)
    {
        builder.ToTable("sightings");
        builder.HasKey(row => new { row.ImportId, row.Row });
    }
}
