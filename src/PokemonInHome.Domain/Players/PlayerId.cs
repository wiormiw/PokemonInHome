namespace PokemonInHome.Domain.Players;

/// <summary>The id of a player. It is also the id of the account that the player signs in with.</summary>
public readonly record struct PlayerId(Guid Value)
{
    public static PlayerId New() => new(Guid.CreateVersion7());

    public override string ToString() => Value.ToString();
}
