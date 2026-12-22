using Microsoft.AspNetCore.Http.HttpResults;
using PokemonInHome.Api.Contracts;
using PokemonInHome.Api.Http;
using PokemonInHome.Application.Abstractions.Messaging;
using PokemonInHome.Application.Chats.InviteToGroup;
using PokemonInHome.Domain.Results;

namespace PokemonInHome.Api.Endpoints.Chats;

internal static class InviteToGroupEndpoint
{
    public static void Map(IEndpointRouteBuilder chats) => chats
        .MapPost("/groups/{id:guid}/invites", Handle)
        .WithName("InviteToGroup")
        .WithSummary("Invite a friend to a group")
        .ProducesProblem(StatusCodes.Status404NotFound)
        .ProducesProblem(StatusCodes.Status409Conflict);

    private static async Task<Results<NoContent, ProblemHttpResult>> Handle(
        Guid id, TrainerRequest request, ICommandHandler<InviteToGroupCommand, Success> handler, CancellationToken cancellationToken) =>
        (await handler.Handle(new InviteToGroupCommand(id, request.TrainerName), cancellationToken)).ToNoContent();
}
