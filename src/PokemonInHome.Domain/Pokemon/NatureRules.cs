namespace PokemonInHome.Domain.Pokemon;

/// <summary>A row of <see cref="Nature"/> gives 10% more of one stat, and a column takes 10% of one. Where both are the same stat, nothing changes.</summary>
public static class NatureRules
{
    private const int Row = 5;
    private const int Count = Row * Row;

    public static Nature Roll(Random random) => (Nature)random.Next(Count);

    /// <summary>Null when this nature changes nothing.</summary>
    public static (Stat More, Stat Less)? ChangeOf(Nature nature) =>
        (More: (Stat)((int)nature / Row), Less: (Stat)((int)nature % Row)) is var change && change.More != change.Less ? change : null;

    public static int On(this Nature nature, Stat stat, int value) => ChangeOf(nature) is not var (more, less)
        ? value
        : stat == more ? value * 110 / 100 : stat == less ? value * 90 / 100 : value;
}
