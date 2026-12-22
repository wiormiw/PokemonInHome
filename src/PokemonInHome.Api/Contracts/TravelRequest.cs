using PokemonInHome.Domain.Species;

namespace PokemonInHome.Api.Contracts;

public sealed record TravelRequest
{
    public required Region Region { get; init; }
}
