using Microsoft.AspNetCore.Http.HttpResults;
using PokemonInHome.Api.Contracts;
using PokemonInHome.Api.Http;
using PokemonInHome.Application.Abstractions.Messaging;
using PokemonInHome.Application.Battles.AcceptBattle;
using PokemonInHome.Domain.Results;

namespace PokemonInHome.Api.Endpoints.Battles;

internal static class AcceptBattleEndpoint
{
    public static void Map(IEndpointRouteBuilder battles) => battles
        .MapPost("/{id:guid}/accept", Handle)
        .WithName("AcceptBattle")
        .WithSummary("Accept a challenge with my team. The battle starts at once, and nobody can trade these Pokémon until it ends.")
        .ProducesValidationProblem()
        .ProducesProblem(StatusCodes.Status404NotFound)
        .ProducesProblem(StatusCodes.Status409Conflict);

    private static async Task<Results<NoContent, ProblemHttpResult>> Handle(
        Guid id, TeamRequest request, ICommandHandler<AcceptBattleCommand, Success> handler, CancellationToken cancellationToken) =>
        (await handler.Handle(new AcceptBattleCommand(id, request.PokemonIds), cancellationToken)).ToNoContent();
}
