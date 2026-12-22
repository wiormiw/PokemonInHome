using Microsoft.AspNetCore.Http.HttpResults;
using PokemonInHome.Api.Http;
using PokemonInHome.Application.Abstractions.Messaging;
using PokemonInHome.Application.Pokedex;
using PokemonInHome.Application.Pokedex.GetPokedex;

namespace PokemonInHome.Api.Endpoints.Pokedex;

internal static class GetPokedexEndpoint
{
    public static void Map(IEndpointRouteBuilder api) => api
        .MapGet("/pokedex", Handle)
        .WithTags("Pokedex")
        .WithName("GetPokedex")
        .WithSummary("The species that I saw and caught. After a catch it can be about a second behind.");

    private static async Task<Results<Ok<PokedexResponse>, ProblemHttpResult>> Handle(
        IQueryHandler<GetPokedexQuery, PokedexResponse> handler, CancellationToken cancellationToken) =>
        (await handler.Handle(new GetPokedexQuery(), cancellationToken)).ToOk();
}
