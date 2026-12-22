using Microsoft.AspNetCore.Http.HttpResults;
using PokemonInHome.Api.Http;
using PokemonInHome.Application.Abstractions.Messaging;
using PokemonInHome.Application.Trades.AcceptTrade;
using PokemonInHome.Domain.Results;

namespace PokemonInHome.Api.Endpoints.Trades;

internal static class AcceptTradeEndpoint
{
    public static void Map(IEndpointRouteBuilder trades) => trades
        .MapPost("/{id:guid}/accept", Handle)
        .WithName("AcceptTrade")
        .WithSummary("Accept a trade that I received. Both Pokémon change owner, and other open trades for them are cancelled.")
        .ProducesProblem(StatusCodes.Status404NotFound)
        .ProducesProblem(StatusCodes.Status409Conflict);

    private static async Task<Results<NoContent, ProblemHttpResult>> Handle(
        Guid id, ICommandHandler<AcceptTradeCommand, Success> handler, CancellationToken cancellationToken) =>
        (await handler.Handle(new AcceptTradeCommand(id), cancellationToken)).ToNoContent();
}
