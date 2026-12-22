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

    /// <summary>A species with this capture rate or less is rare.</summary>
    public const int RareCaptureRate = 45;

    /// <summary>Each meeting without a rare one, in the same place, makes the rare ones there heavier. It stops growing after this many.</summary>
    public const int MaxPatience = 5;

    /// <summary>A longer walk away starts the wait again.</summary>
    public static readonly TimeSpan PatienceWindow = TimeSpan.FromMinutes(30);

    public static readonly TimeSpan Lifetime = TimeSpan.FromMinutes(5);

    /// <summary>A legend waits for this many meetings, so it is not lost when something else jumps out on the way.</summary>
    public const int LegendStay = 5;

    /// <summary>The time between two starts, so nobody can reroll quickly for a rare species.</summary>
    public static readonly TimeSpan Cooldown = TimeSpan.FromSeconds(3);

    /// <summary>The weight of a species in the draw. With a patience of 5, a rare one is six times as likely.</summary>
    public static int Weight(int captureRate, int patience) => captureRate <= RareCaptureRate ? captureRate * (1 + patience) : captureRate;

    /// <summary>The chance that one meeting brings a legend near: 1 in 200 for each legend that the trainer earned and does not have. Nothing is promised.</summary>
    public static double LegendChance(int waiting) => waiting / 200.0;

    /// <summary>0.11 for a legendary Pokémon (capture rate 3) to 0.90 for the most common ones (255).</summary>
    public static double CatchChance(int captureRate) => 0.10 + 0.80 * captureRate / 255;
}
