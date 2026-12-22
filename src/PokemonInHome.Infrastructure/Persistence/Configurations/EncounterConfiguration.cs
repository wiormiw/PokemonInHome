using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PokemonInHome.Domain.Encounters;
using PokemonInHome.Domain.Players;
using PokemonInHome.Domain.Species;

namespace PokemonInHome.Infrastructure.Persistence.Configurations;

internal sealed class EncounterConfiguration : IEntityTypeConfiguration<Encounter>
{
    public void Configure(EntityTypeBuilder<Encounter> builder)
    {
        builder.ToTable("encounters");
        builder.Property(encounter => encounter.Id).ValueGeneratedNever();
        builder.Property(encounter => encounter.State).HasConversion<string>().HasMaxLength(10);
        builder.ComplexProperty(encounter => encounter.Ivs);
        builder.Property(encounter => encounter.Nature).HasConversion<string>().HasMaxLength(10);
        builder.HasOne<Player>().WithMany().HasForeignKey(encounter => encounter.PlayerId);
        builder.HasOne<PokemonSpecies>().WithMany().HasForeignKey(encounter => encounter.SpeciesId).OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(encounter => new { encounter.PlayerId, encounter.StartedAt });
        // One active encounter for each player, also when two requests start one at the same time.
        builder.HasIndex(encounter => encounter.PlayerId, "ix_encounters_one_active").IsUnique().HasFilter("state = 'Active'");
    }
}
