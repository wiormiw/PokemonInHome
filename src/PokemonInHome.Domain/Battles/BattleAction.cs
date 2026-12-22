namespace PokemonInHome.Domain.Battles;

/// <summary>What a player does in one turn.</summary>
public enum BattleAction
{
    /// <summary>A weak Normal attack that always hits and comes before the others.</summary>
    Quick,

    /// <summary>A strong attack of the first type of the Pokémon. It can miss.</summary>
    Primary,

    /// <summary>The same with the second type, when the Pokémon has one.</summary>
    Secondary,

    SwitchTo1,
    SwitchTo2,
    SwitchTo3,

    /// <summary>The server takes the attack that does the most to the Pokémon on the other side. It never switches.</summary>
    Auto,
}
