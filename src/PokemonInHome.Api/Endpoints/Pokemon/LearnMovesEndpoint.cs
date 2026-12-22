using Microsoft.AspNetCore.Http.HttpResults;
using PokemonInHome.Api.Contracts;
using PokemonInHome.Api.Http;
using PokemonInHome.Application.Abstractions.Messaging;
using PokemonInHome.Application.Pokemon.LearnMoves;
using PokemonInHome.Domain.Results;

namespace PokemonInHome.Api.Endpoints.Pokemon;

internal static class LearnMovesEndpoint
{
    public static void Map(IEndpointRouteBuilder pokemon) => pokemon
        .MapPut("/{id:guid}/moves", Handle)
        .WithName("LearnMoves")
        .WithSummary("Choose the three attacks for the next battles")
        .ProducesValidationProblem()
        .ProducesProblem(StatusCodes.Status404NotFound);

    private static async Task<Results<NoContent, ProblemHttpResult>> Handle(
        Guid id, MovesRequest request, ICommandHandler<LearnMovesCommand, Success> handler, CancellationToken cancellationToken) =>
        (await handler.Handle(new LearnMovesCommand(id, request.Moves), cancellationToken)).ToNoContent();
}
