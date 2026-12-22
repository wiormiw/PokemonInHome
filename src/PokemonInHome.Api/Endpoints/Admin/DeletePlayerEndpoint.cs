using Microsoft.AspNetCore.Http.HttpResults;
using PokemonInHome.Api.Http;
using PokemonInHome.Application.Abstractions.Messaging;
using PokemonInHome.Application.Staff.DeletePlayer;
using PokemonInHome.Domain.Results;
using PokemonInHome.Domain.Staff;

namespace PokemonInHome.Api.Endpoints.Admin;

internal static class DeletePlayerEndpoint
{
    public static void Map(IEndpointRouteBuilder admin) => admin
        .MapDelete("/players/{id:guid}", Handle)
        .RequireAuthorization(nameof(Permission.DeletePlayers))
        .WithName("DeletePlayer")
        .WithSummary("Delete the account of a player for ever")
        .ProducesProblem(StatusCodes.Status404NotFound);

    private static async Task<Results<NoContent, ProblemHttpResult>> Handle(
        Guid id, ICommandHandler<DeletePlayerCommand, Success> handler, CancellationToken cancellationToken) =>
        (await handler.Handle(new DeletePlayerCommand(id), cancellationToken)).ToNoContent();
}
