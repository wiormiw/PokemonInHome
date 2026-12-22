using Microsoft.AspNetCore.Http.HttpResults;
using PokemonInHome.Api.Http;
using PokemonInHome.Application.Abstractions.Messaging;
using PokemonInHome.Application.Encounters.GetLegend;

namespace PokemonInHome.Api.Endpoints.Encounters;

internal static class GetLegendEndpoint
{
    public static void Map(IEndpointRouteBuilder encounters) => encounters
        .MapGet("/legend", Handle)
        .WithName("GetLegend")
        .WithSummary("Is a legendary Pokémon near? Then the client changes the sky. Read it again after each catch and each trip.");

    private static async Task<Results<Ok<LegendResponse>, ProblemHttpResult>> Handle(
        IQueryHandler<GetLegendQuery, LegendResponse> handler, CancellationToken cancellationToken) =>
        (await handler.Handle(new GetLegendQuery(), cancellationToken)).ToOk();
}
