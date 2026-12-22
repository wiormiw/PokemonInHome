namespace PokemonInHome.Domain.Encounters;

/// <summary>All the numbers of catching, in one place.</summary>
public static class EncounterRules
{
    public const int MinLevel = 2;
    public const int MaxLevel = 50;
    public const int MaxIv = 31;

    public static readonly TimeSpan Lifetime = TimeSpan.FromMinutes(5);

    /// <summary>The time between two starts, so nobody can reroll quickly for a rare species.</summary>
    public static readonly TimeSpan Cooldown = TimeSpan.FromSeconds(10);
}
