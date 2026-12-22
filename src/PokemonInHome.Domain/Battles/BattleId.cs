namespace PokemonInHome.Domain.Battles;

public readonly record struct BattleId(Guid Value)
{
    public static BattleId New() => new(Guid.CreateVersion7());

    public override string ToString() => Value.ToString();
}
