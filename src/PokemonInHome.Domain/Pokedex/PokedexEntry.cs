using PokemonInHome.Domain.Abstractions;
using PokemonInHome.Domain.Players;
using PokemonInHome.Domain.Species;

namespace PokemonInHome.Domain.Pokedex;

/// <summary>What one player knows about one species. There is no entry for a species that the player never saw.</summary>
public sealed class PokedexEntry : AggregateRoot<PokedexEntryId>
{
    private PokedexEntry() { }

    public PlayerId PlayerId { get; private init; }

    public SpeciesId SpeciesId { get; private init; }

    public DateTimeOffset SeenAt { get; private init; }

    public DateTimeOffset? CaughtAt { get; private set; }

    public static PokedexEntry See(PlayerId player, SpeciesId species, DateTimeOffset now) =>
        new() { Id = PokedexEntryId.New(), PlayerId = player, SpeciesId = species, SeenAt = now };

    /// <summary>Later catches keep the first date.</summary>
    public void MarkCaught(DateTimeOffset now) => CaughtAt ??= now;
}
