using PokemonInHome.Application.Species;

namespace PokemonInHome.Application.Encounters;

/// <summary>Picks a species with its capture rate as the weight, so species that are hard to catch are also hard to find.</summary>
internal static class SpeciesPicker
{
    public static SpeciesResponse Pick(IReadOnlyList<SpeciesResponse> species, Random random)
    {
        var roll = random.Next(species.Sum(one => one.CaptureRate));
        foreach (var one in species)
        {
            roll -= one.CaptureRate;
            if (roll < 0) return one;
        }
        throw new InvalidOperationException("There are no species. Is the database seeded?");
    }
}
