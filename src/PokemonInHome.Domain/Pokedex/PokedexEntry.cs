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

    /// <summary>The player has or had a shiny one.</summary>
    public bool HasShiny { get; private set; }

    public static PokedexEntry See(PlayerId player, SpeciesId species, DateTimeOffset now) =>
        new() { Id = PokedexEntryId.New(), PlayerId = player, SpeciesId = species, SeenAt = now };

    /// <summary>Later catches keep the first date.</summary>
    public void MarkCaught(DateTimeOffset now, bool isShiny = false)
    {
        CaughtAt ??= now;
        HasShiny |= isShiny;
    }
}
