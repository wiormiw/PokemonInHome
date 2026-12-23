namespace PokemonInHome.Domain.Battles;

public enum BattleState
{
    Pending,
    Active,
    Finished,
    Declined,

    /// <summary>Nobody answered the challenge.</summary>
    Expired,

    /// <summary>The opponent has no Pokémon, so the answer was no at once.</summary>
    NoTeam,
}
