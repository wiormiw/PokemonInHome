using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PokemonInHome.Domain.Species;
using PokemonInHome.Infrastructure.Persistence.Seed;

namespace PokemonInHome.Infrastructure.Persistence.Configurations;

internal sealed class PokemonSpeciesConfiguration : IEntityTypeConfiguration<PokemonSpecies>
{
    public void Configure(EntityTypeBuilder<PokemonSpecies> builder)
    {
        builder.ToTable("species");
        builder.HasKey(species => species.Id);
        builder.Property(species => species.Id).ValueGeneratedNever();
        builder.Property(species => species.Name).HasMaxLength(20);
        builder.Property(species => species.Type1).HasConversion<string>().HasMaxLength(10);
        builder.Property(species => species.Type2).HasConversion<string>().HasMaxLength(10);
        builder.Property(species => species.Place).HasConversion<string>().HasMaxLength(10);
        builder.HasData(SpeciesSeed.Load());
    }
}
