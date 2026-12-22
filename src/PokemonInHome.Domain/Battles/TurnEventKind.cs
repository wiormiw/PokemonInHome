namespace PokemonInHome.Domain.Battles;

public enum TurnEventKind
{
    Attack,
    Faint,

    /// <summary>This Pokémon came in.</summary>
    Switch,
}
