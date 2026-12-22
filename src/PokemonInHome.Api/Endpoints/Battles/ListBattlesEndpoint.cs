using Microsoft.AspNetCore.Http.HttpResults;
using PokemonInHome.Api.Http;
using PokemonInHome.Application.Abstractions.Messaging;
using PokemonInHome.Application.Battles.ListBattles;

namespace PokemonInHome.Api.Endpoints.Battles;

internal static class ListBattlesEndpoint
{
    public static void Map(IEndpointRouteBuilder battles) => battles
        .MapGet("/", Handle)
        .WithName("ListBattles")
        .WithSummary("My challenges, my running battle, and my last 20 battles");

    private static async Task<Results<Ok<BattlesResponse>, ProblemHttpResult>> Handle(
        IQueryHandler<ListBattlesQuery, BattlesResponse> handler, CancellationToken cancellationToken) =>
        (await handler.Handle(new ListBattlesQuery(), cancellationToken)).ToOk();
}
