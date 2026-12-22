namespace PokemonInHome.Domain.Encounters;

/// <summary>All the numbers of catching, in one place.</summary>
public static class EncounterRules
{
    public const int LegendLevel = 50;
    public const int MaxIv = 31;

    /// <summary>After a miss.</summary>
    public const double FleeChance = 0.15;

    /// <summary>The games have 1 in 4096. This game is smaller, so a player should meet one.</summary>
    public const double ShinyChance = 1.0 / 256;

    public static readonly TimeSpan Lifetime = TimeSpan.FromMinutes(5);

    /// <summary>A legend that got away comes back after this time.</summary>
    public static readonly TimeSpan LegendRest = TimeSpan.FromHours(1);

    /// <summary>The time between two starts, so nobody can reroll quickly for a rare species.</summary>
    public static readonly TimeSpan Cooldown = TimeSpan.FromSeconds(3);

    /// <summary>0.11 for a legendary Pokémon (capture rate 3) to 0.90 for the most common ones (255).</summary>
    public static double CatchChance(int captureRate) => 0.10 + 0.80 * captureRate / 255;
}
