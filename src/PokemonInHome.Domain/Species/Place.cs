namespace PokemonInHome.Domain.Species;

/// <summary>Where a species lives. Each region has all of them.</summary>
public enum Place
{
    Meadow,
    Forest,
    Shore,
    /// <summary>Deep water. The player needs a boat, and the Pokémon are strong.</summary>
    Sea,
    Mountain,
    Cave,
    Town,
}
