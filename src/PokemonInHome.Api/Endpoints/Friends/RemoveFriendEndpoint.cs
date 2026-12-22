using Microsoft.AspNetCore.Http.HttpResults;
using PokemonInHome.Api.Http;
using PokemonInHome.Application.Abstractions.Messaging;
using PokemonInHome.Application.Friends.RemoveFriend;
using PokemonInHome.Domain.Results;

namespace PokemonInHome.Api.Endpoints.Friends;

internal static class RemoveFriendEndpoint
{
    public static void Map(IEndpointRouteBuilder friends) => friends
        .MapDelete("/{trainerName}", Handle)
        .WithName("RemoveFriend")
        .WithSummary("End a friendship, say no to a question, or take a question back")
        .ProducesProblem(StatusCodes.Status404NotFound);

    private static async Task<Results<NoContent, ProblemHttpResult>> Handle(
        string trainerName, ICommandHandler<RemoveFriendCommand, Success> handler, CancellationToken cancellationToken) =>
        (await handler.Handle(new RemoveFriendCommand(trainerName), cancellationToken)).ToNoContent();
}
