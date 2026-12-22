namespace PokemonInHome.Domain.Battles;

public enum TurnEventKind
{
    Attack,
    Faint,

    /// <summary>This Pokémon came in.</summary>
    Switch,

    /// <summary>This Pokémon got HP back.</summary>
    Heal,

    /// <summary>This Pokémon is slow now, until it goes out.</summary>
    Slowed,
}
