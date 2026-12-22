using PokemonInHome.Domain.Species;

namespace PokemonInHome.Api.Contracts;

public sealed record EncounterRequest
{
    /// <summary>Where the player looks.</summary>
    public required Place Place { get; init; }
}
