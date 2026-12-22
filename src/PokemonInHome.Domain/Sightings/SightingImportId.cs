namespace PokemonInHome.Domain.Sightings;

public readonly record struct SightingImportId(Guid Value)
{
    public static SightingImportId New() => new(Guid.CreateVersion7());

    public override string ToString() => Value.ToString();
}
