using Microsoft.AspNetCore.Http.HttpResults;
using PokemonInHome.Api.Http;
using PokemonInHome.Application.Abstractions.Messaging;
using PokemonInHome.Application.Battles.ForfeitBattle;
using PokemonInHome.Domain.Results;

namespace PokemonInHome.Api.Endpoints.Battles;

internal static class ForfeitBattleEndpoint
{
    public static void Map(IEndpointRouteBuilder battles) => battles
        .MapPost("/{id:guid}/forfeit", Handle)
        .WithName("ForfeitBattle")
        .WithSummary("Give up. The other player wins.")
        .ProducesProblem(StatusCodes.Status404NotFound)
        .ProducesProblem(StatusCodes.Status409Conflict);

    private static async Task<Results<NoContent, ProblemHttpResult>> Handle(
        Guid id, ICommandHandler<ForfeitBattleCommand, Success> handler, CancellationToken cancellationToken) =>
        (await handler.Handle(new ForfeitBattleCommand(id), cancellationToken)).ToNoContent();
}
