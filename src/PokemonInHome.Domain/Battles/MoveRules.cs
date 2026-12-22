using PokemonInHome.Domain.Species;

namespace PokemonInHome.Domain.Battles;

/// <summary>Which attacks a Pokémon can learn, and what they do. All of it follows from its types, so there is no list for each species.</summary>
public static class MoveRules
{
    /// <summary>A Pokémon takes this many attacks into a battle.</summary>
    public const int Known = 3;

    public const int MaxHeals = 2;

    /// <summary>What a Pokémon with these types can learn. The first three are the ones that it knows from the start.</summary>
    public static IReadOnlyList<BattleAction> PoolOf(PokemonType? second) => second is null
        ? [BattleAction.Quick, BattleAction.Primary, BattleAction.Heavy, BattleAction.Cover, BattleAction.Slow, BattleAction.Heal]
        : [BattleAction.Quick, BattleAction.Primary, BattleAction.Secondary, BattleAction.Heavy, BattleAction.Cover, BattleAction.Slow, BattleAction.Heal];

    public static IReadOnlyList<BattleAction> FirstOf(PokemonType? second) => [.. PoolOf(second).Take(Known)];

    public static PokemonType TypeOf(BattleAction move, PokemonType first, PokemonType? second) => move switch
    {
        BattleAction.Primary or BattleAction.Heavy or BattleAction.Slow => first,
        BattleAction.Secondary => second!.Value,
        BattleAction.Cover => CoverOf(first, second),
        _ => PokemonType.Normal,
    };

    public static int PowerOf(BattleAction move) => move switch
    {
        BattleAction.Primary or BattleAction.Secondary => 80,
        BattleAction.Heavy => 120,
        BattleAction.Cover => 70,
        BattleAction.Slow => 50,
        BattleAction.Quick => 40,
        _ => 0,
    };

    public static double AccuracyOf(BattleAction move) => move switch
    {
        BattleAction.Primary or BattleAction.Secondary => 0.9,
        BattleAction.Heavy => 0.7,
        _ => 1,
    };

    /// <summary>The type that beats the most of the types that beat this Pokémon. The first one of <see cref="PokemonType"/> when two are as good.</summary>
    private static PokemonType CoverOf(PokemonType first, PokemonType? second)
    {
        var all = Enum.GetValues<PokemonType>();
        var dangers = all.Where(danger => TypeChart.Effectiveness(danger, first, second) > 1).ToList();
        return all.Where(type => type != first && type != second)
            .MaxBy(type => dangers.Count(danger => TypeChart.Effectiveness(type, danger, null) > 1));
    }
}
