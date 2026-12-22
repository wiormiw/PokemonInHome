using Microsoft.AspNetCore.Http.HttpResults;
using PokemonInHome.Api.Http;
using PokemonInHome.Application.Abstractions.Messaging;
using PokemonInHome.Application.Chats.JoinGroup;
using PokemonInHome.Domain.Results;

namespace PokemonInHome.Api.Endpoints.Chats;

internal static class JoinGroupEndpoint
{
    public static void Map(IEndpointRouteBuilder chats) => chats
        .MapPost("/groups/{id:guid}/join", Handle)
        .WithName("JoinGroup")
        .WithSummary("Say yes to an invite")
        .ProducesProblem(StatusCodes.Status404NotFound)
        .ProducesProblem(StatusCodes.Status409Conflict);

    private static async Task<Results<NoContent, ProblemHttpResult>> Handle(
        Guid id, ICommandHandler<JoinGroupCommand, Success> handler, CancellationToken cancellationToken) =>
        (await handler.Handle(new JoinGroupCommand(id), cancellationToken)).ToNoContent();
}
