namespace PokemonInHome.Domain.Battles;

public enum BattleState
{
    Pending,
    Active,
    Finished,
    Declined,

    /// <summary>Nobody answered the challenge.</summary>
    Expired,
}
