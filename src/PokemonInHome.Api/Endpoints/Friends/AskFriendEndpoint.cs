using Microsoft.AspNetCore.Http.HttpResults;
using PokemonInHome.Api.Contracts;
using PokemonInHome.Api.Http;
using PokemonInHome.Application.Abstractions.Messaging;
using PokemonInHome.Application.Friends.AskFriend;
using PokemonInHome.Domain.Results;

namespace PokemonInHome.Api.Endpoints.Friends;

internal static class AskFriendEndpoint
{
    public static void Map(IEndpointRouteBuilder friends) => friends
        .MapPost("/", Handle)
        .WithName("AskFriend")
        .WithSummary("Ask a trainer to be friends. When they asked first, this is the yes.")
        .ProducesValidationProblem()
        .ProducesProblem(StatusCodes.Status404NotFound)
        .ProducesProblem(StatusCodes.Status409Conflict);

    private static async Task<Results<NoContent, ProblemHttpResult>> Handle(
        FriendRequest request, ICommandHandler<AskFriendCommand, Success> handler, CancellationToken cancellationToken) =>
        (await handler.Handle(new AskFriendCommand(request.TrainerName), cancellationToken)).ToNoContent();
}
