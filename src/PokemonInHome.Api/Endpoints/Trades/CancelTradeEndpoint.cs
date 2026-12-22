using Microsoft.AspNetCore.Http.HttpResults;
using PokemonInHome.Api.Http;
using PokemonInHome.Application.Abstractions.Messaging;
using PokemonInHome.Application.Trades.CancelTrade;
using PokemonInHome.Domain.Results;

namespace PokemonInHome.Api.Endpoints.Trades;

internal static class CancelTradeEndpoint
{
    public static void Map(IEndpointRouteBuilder trades) => trades
        .MapPost("/{id:guid}/cancel", Handle)
        .WithName("CancelTrade")
        .WithSummary("Take back a trade that I sent")
        .ProducesProblem(StatusCodes.Status404NotFound)
        .ProducesProblem(StatusCodes.Status409Conflict);

    private static async Task<Results<NoContent, ProblemHttpResult>> Handle(
        Guid id, ICommandHandler<CancelTradeCommand, Success> handler, CancellationToken cancellationToken) =>
        (await handler.Handle(new CancelTradeCommand(id), cancellationToken)).ToNoContent();
}
