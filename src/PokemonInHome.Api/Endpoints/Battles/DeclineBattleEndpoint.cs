using Microsoft.AspNetCore.Http.HttpResults;
using PokemonInHome.Api.Http;
using PokemonInHome.Application.Abstractions.Messaging;
using PokemonInHome.Application.Battles.DeclineBattle;
using PokemonInHome.Domain.Results;

namespace PokemonInHome.Api.Endpoints.Battles;

internal static class DeclineBattleEndpoint
{
    public static void Map(IEndpointRouteBuilder battles) => battles
        .MapPost("/{id:guid}/decline", Handle)
        .WithName("DeclineBattle")
        .WithSummary("Say no to a challenge, or take back my own")
        .ProducesProblem(StatusCodes.Status404NotFound)
        .ProducesProblem(StatusCodes.Status409Conflict);

    private static async Task<Results<NoContent, ProblemHttpResult>> Handle(
        Guid id, ICommandHandler<DeclineBattleCommand, Success> handler, CancellationToken cancellationToken) =>
        (await handler.Handle(new DeclineBattleCommand(id), cancellationToken)).ToNoContent();
}
