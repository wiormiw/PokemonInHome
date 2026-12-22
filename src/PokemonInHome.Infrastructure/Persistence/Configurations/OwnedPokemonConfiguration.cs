using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PokemonInHome.Domain.Players;
using PokemonInHome.Domain.Pokemon;
using PokemonInHome.Domain.Species;

namespace PokemonInHome.Infrastructure.Persistence.Configurations;

internal sealed class OwnedPokemonConfiguration : IEntityTypeConfiguration<OwnedPokemon>
{
    public void Configure(EntityTypeBuilder<OwnedPokemon> builder)
    {
        builder.ToTable("owned_pokemon");
        builder.Property(pokemon => pokemon.Id).ValueGeneratedNever();
        builder.ComplexProperty(pokemon => pokemon.Ivs);
        builder.Property(pokemon => pokemon.Nature).HasConversion<string>().HasMaxLength(10);
        builder.PrimitiveCollection(pokemon => pokemon.Moves).ElementType(move => move.HasConversion<string>());
        builder.HasOne<Player>().WithMany().HasForeignKey(pokemon => pokemon.OwnerId).OnDelete(DeleteBehavior.Cascade);
        builder.HasOne<Player>().WithMany().HasForeignKey(pokemon => pokemon.OriginalTrainerId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<PokemonSpecies>().WithMany().HasForeignKey(pokemon => pokemon.SpeciesId).OnDelete(DeleteBehavior.Restrict);
        builder.Property(pokemon => pokemon.CardCode).HasMaxLength(OwnedPokemon.CardCodeLength);
        builder.HasIndex(pokemon => pokemon.CardCode).IsUnique();
        builder.HasIndex(pokemon => new { pokemon.OwnerId, pokemon.CaughtAt, pokemon.Id });
    }
}
