using PokemonInHome.Domain.Sightings;
using PokemonInHome.Domain.Species;

namespace PokemonInHome.Infrastructure.Sightings;

/// <summary>Only the shape of the table, for the migration. The import writes it with COPY, because EF would track each row.</summary>
internal sealed class SightingRow
{
    public SightingImportId ImportId { get; init; }

    /// <summary>From 1, in the order of the file. A batch that is written two times breaks the key.</summary>
    public long Row { get; init; }

    public SpeciesId SpeciesId { get; init; }

    public double Latitude { get; init; }

    public double Longitude { get; init; }

    public DateTimeOffset SeenAt { get; init; }
}
