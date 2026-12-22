using PokemonInHome.Domain.Species;

namespace PokemonInHome.Domain.Sightings;

/// <summary>All sightings of one species. The import adds to it, so nobody has to count millions of rows.</summary>
public sealed class SightingCount
{
    private SightingCount() { }

    public SpeciesId SpeciesId { get; private init; }

    public long Count { get; private init; }
}
