using Microsoft.AspNetCore.Http.HttpResults;
using PokemonInHome.Api.Contracts;
using PokemonInHome.Api.Http;
using PokemonInHome.Application.Abstractions.Messaging;
using PokemonInHome.Application.Staff.SuspendPlayer;
using PokemonInHome.Domain.Results;
using PokemonInHome.Domain.Staff;

namespace PokemonInHome.Api.Endpoints.Admin;

internal static class SuspendPlayerEndpoint
{
    public static void Map(IEndpointRouteBuilder admin) => admin
        .MapPost("/players/{id:guid}/suspension", Handle)
        .RequireAuthorization(nameof(Permission.SuspendPlayers))
        .WithName("SuspendPlayer")
        .WithSummary("Sign a player out and keep them out. A moderator can do it for 7 days at most")
        .ProducesValidationProblem()
        .ProducesProblem(StatusCodes.Status404NotFound);

    private static async Task<Results<NoContent, ProblemHttpResult>> Handle(
        Guid id, SuspendPlayerRequest request, ICommandHandler<SuspendPlayerCommand, Success> handler, CancellationToken cancellationToken) =>
        (await handler.Handle(new SuspendPlayerCommand(id, request.Days, request.Reason), cancellationToken)).ToNoContent();
}
