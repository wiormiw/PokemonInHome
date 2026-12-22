namespace PokemonInHome.Domain.Species;

public static class RegionRules
{
    public static Region Of(SpeciesId species) => species.Value switch
    {
        <= 151 => Region.Kanto,
        <= 251 => Region.Johto,
        _ => Region.Hoenn,
    };

    /// <summary>More than half of the species. Then the trainer can go on to another region.</summary>
    public static bool IsDone(int caught, int total) => caught * 2 > total;

    /// <summary>
    /// How many legends of a region the trainer earned, with the number of different common species that they caught there.
    /// The legends come in equal steps, and the last one comes before the region is complete.
    /// </summary>
    public static int EarnedLegends(int caughtCommon, int common, int legends) => Math.Min(legends, caughtCommon * (legends + 1) / common);
}
