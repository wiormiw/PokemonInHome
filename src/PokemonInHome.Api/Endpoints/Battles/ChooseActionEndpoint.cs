using Microsoft.AspNetCore.Http.HttpResults;
using PokemonInHome.Api.Contracts;
using PokemonInHome.Api.Http;
using PokemonInHome.Application.Abstractions.Messaging;
using PokemonInHome.Application.Battles.ChooseAction;
using PokemonInHome.Domain.Results;

namespace PokemonInHome.Api.Endpoints.Battles;

internal static class ChooseActionEndpoint
{
    public static void Map(IEndpointRouteBuilder battles) => battles
        .MapPost("/{id:guid}/actions", Handle)
        .WithName("ChooseAction")
        .WithSummary("Choose for this turn, within 60 seconds. The turn runs when both players chose.")
        .ProducesValidationProblem()
        .ProducesProblem(StatusCodes.Status404NotFound)
        .ProducesProblem(StatusCodes.Status409Conflict);

    private static async Task<Results<NoContent, ProblemHttpResult>> Handle(
        Guid id, ActionRequest request, ICommandHandler<ChooseActionCommand, Success> handler, CancellationToken cancellationToken) =>
        (await handler.Handle(new ChooseActionCommand(id, request.Turn, request.Action), cancellationToken)).ToNoContent();
}
