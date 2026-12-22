using Microsoft.AspNetCore.Http.HttpResults;
using PokemonInHome.Api.Http;
using PokemonInHome.Application.Abstractions.Messaging;
using PokemonInHome.Application.Staff.EndSuspension;
using PokemonInHome.Domain.Results;
using PokemonInHome.Domain.Staff;

namespace PokemonInHome.Api.Endpoints.Admin;

internal static class EndSuspensionEndpoint
{
    public static void Map(IEndpointRouteBuilder admin) => admin
        .MapDelete("/players/{id:guid}/suspension", Handle)
        .RequireAuthorization(nameof(Permission.SuspendPlayers))
        .WithName("EndSuspension")
        .WithSummary("Let a suspended player come back")
        .ProducesProblem(StatusCodes.Status404NotFound);

    private static async Task<Results<NoContent, ProblemHttpResult>> Handle(
        Guid id, ICommandHandler<EndSuspensionCommand, Success> handler, CancellationToken cancellationToken) =>
        (await handler.Handle(new EndSuspensionCommand(id), cancellationToken)).ToNoContent();
}
