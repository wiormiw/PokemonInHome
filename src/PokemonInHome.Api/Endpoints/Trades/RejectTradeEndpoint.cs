using Microsoft.AspNetCore.Http.HttpResults;
using PokemonInHome.Api.Http;
using PokemonInHome.Application.Abstractions.Messaging;
using PokemonInHome.Application.Trades.RejectTrade;
using PokemonInHome.Domain.Results;

namespace PokemonInHome.Api.Endpoints.Trades;

internal static class RejectTradeEndpoint
{
    public static void Map(IEndpointRouteBuilder trades) => trades
        .MapPost("/{id:guid}/reject", Handle)
        .WithName("RejectTrade")
        .WithSummary("Refuse a trade that I received")
        .ProducesProblem(StatusCodes.Status404NotFound)
        .ProducesProblem(StatusCodes.Status409Conflict);

    private static async Task<Results<NoContent, ProblemHttpResult>> Handle(
        Guid id, ICommandHandler<RejectTradeCommand, Success> handler, CancellationToken cancellationToken) =>
        (await handler.Handle(new RejectTradeCommand(id), cancellationToken)).ToNoContent();
}
