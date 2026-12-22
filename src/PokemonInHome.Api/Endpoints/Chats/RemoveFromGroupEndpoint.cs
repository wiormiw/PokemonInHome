using Microsoft.AspNetCore.Http.HttpResults;
using PokemonInHome.Api.Http;
using PokemonInHome.Application.Abstractions.Messaging;
using PokemonInHome.Application.Chats.RemoveFromGroup;
using PokemonInHome.Domain.Results;

namespace PokemonInHome.Api.Endpoints.Chats;

internal static class RemoveFromGroupEndpoint
{
    public static void Map(IEndpointRouteBuilder chats) => chats
        .MapDelete("/groups/{id:guid}/members/{trainerName}", Handle)
        .WithName("RemoveFromGroup")
        .WithSummary("Leave a group or say no to an invite, with my own name. The first member can remove others.")
        .ProducesProblem(StatusCodes.Status404NotFound)
        .ProducesProblem(StatusCodes.Status409Conflict);

    private static async Task<Results<NoContent, ProblemHttpResult>> Handle(
        Guid id, string trainerName, ICommandHandler<RemoveFromGroupCommand, Success> handler, CancellationToken cancellationToken) =>
        (await handler.Handle(new RemoveFromGroupCommand(id, trainerName), cancellationToken)).ToNoContent();
}
