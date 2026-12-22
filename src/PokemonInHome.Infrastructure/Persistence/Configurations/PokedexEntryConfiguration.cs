using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PokemonInHome.Domain.Players;
using PokemonInHome.Domain.Pokedex;
using PokemonInHome.Domain.Species;

namespace PokemonInHome.Infrastructure.Persistence.Configurations;

internal sealed class PokedexEntryConfiguration : IEntityTypeConfiguration<PokedexEntry>
{
    public void Configure(EntityTypeBuilder<PokedexEntry> builder)
    {
        builder.ToTable("pokedex_entries");
        builder.Property(entry => entry.Id).ValueGeneratedNever();
        builder.HasOne<Player>().WithMany().HasForeignKey(entry => entry.PlayerId);
        builder.HasOne<PokemonSpecies>().WithMany().HasForeignKey(entry => entry.SpeciesId).OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(entry => new { entry.PlayerId, entry.SpeciesId }).IsUnique();
    }
}
