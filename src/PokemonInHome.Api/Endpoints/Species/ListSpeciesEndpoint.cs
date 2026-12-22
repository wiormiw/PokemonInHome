using Microsoft.AspNetCore.Http.HttpResults;
using PokemonInHome.Api.Http;
using PokemonInHome.Application.Abstractions.Messaging;
using PokemonInHome.Application.Species;
using PokemonInHome.Application.Species.ListSpecies;

namespace PokemonInHome.Api.Endpoints.Species;

internal static class ListSpeciesEndpoint
{
    public static void Map(IEndpointRouteBuilder api) => api
        .MapGet("/species", Handle)
        .WithTags("Species")
        .WithName("ListSpecies")
        .WithSummary("All 151 species in Pokédex order")
        .CachedByBrowser();

    private static async Task<Results<Ok<SpeciesResponse[]>, ProblemHttpResult>> Handle(
        IQueryHandler<ListSpeciesQuery, SpeciesResponse[]> handler, CancellationToken cancellationToken) =>
        (await handler.Handle(new ListSpeciesQuery(), cancellationToken)).ToOk();
}
