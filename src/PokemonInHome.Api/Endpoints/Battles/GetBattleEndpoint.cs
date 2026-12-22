using Microsoft.AspNetCore.Http.HttpResults;
using PokemonInHome.Api.Http;
using PokemonInHome.Application.Abstractions.Messaging;
using PokemonInHome.Application.Battles.GetBattle;

namespace PokemonInHome.Api.Endpoints.Battles;

internal static class GetBattleEndpoint
{
    public static void Map(IEndpointRouteBuilder battles) => battles
        .MapGet("/{id:guid}", Handle)
        .WithName("GetBattle")
        .WithSummary("One of my battles, with what happened in the last turn")
        .ProducesProblem(StatusCodes.Status404NotFound);

    private static async Task<Results<Ok<BattleResponse>, ProblemHttpResult>> Handle(
        Guid id, IQueryHandler<GetBattleQuery, BattleResponse> handler, CancellationToken cancellationToken) =>
        (await handler.Handle(new GetBattleQuery(id), cancellationToken)).ToOk();
}
