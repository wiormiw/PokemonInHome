using System.ComponentModel.DataAnnotations;

namespace PokemonInHome.Infrastructure.Sightings;

/// <summary>The sightings import. Bound from "Sightings" and checked at startup.</summary>
internal sealed class SightingOptions
{
    public const string Section = "Sightings";

    /// <summary>The uploads that wait. All instances of the app must see the same folder.</summary>
    [Required]
    public string Folder { get; init; } = Path.Combine(Path.GetTempPath(), "pokemon-in-home-sightings");

    /// <summary>The rows of one transaction. After a crash, at most this many are read again.</summary>
    [Range(1, 1_000_000)]
    public int BatchSize { get; init; } = 50_000;

    /// <summary>The wait between two looks for a new import.</summary>
    [Range(typeof(TimeSpan), "00:00:00.010", "00:10:00")]
    public TimeSpan PollInterval { get; init; } = TimeSpan.FromSeconds(1);
}
