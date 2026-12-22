using Microsoft.AspNetCore.Http.HttpResults;
using PokemonInHome.Api.Http;
using PokemonInHome.Application.Abstractions.Messaging;
using PokemonInHome.Application.Friends.UnblockPlayer;
using PokemonInHome.Domain.Results;

namespace PokemonInHome.Api.Endpoints.Friends;

internal static class UnblockPlayerEndpoint
{
    public static void Map(IEndpointRouteBuilder friends) => friends
        .MapDelete("/{trainerName}", Handle)
        .WithName("UnblockPlayer")
        .WithSummary("Take a block back")
        .ProducesProblem(StatusCodes.Status404NotFound);

    private static async Task<Results<NoContent, ProblemHttpResult>> Handle(
        string trainerName, ICommandHandler<UnblockPlayerCommand, Success> handler, CancellationToken cancellationToken) =>
        (await handler.Handle(new UnblockPlayerCommand(trainerName), cancellationToken)).ToNoContent();
}
