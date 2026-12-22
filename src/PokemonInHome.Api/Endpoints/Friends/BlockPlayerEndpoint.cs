using Microsoft.AspNetCore.Http.HttpResults;
using PokemonInHome.Api.Contracts;
using PokemonInHome.Api.Http;
using PokemonInHome.Application.Abstractions.Messaging;
using PokemonInHome.Application.Friends.BlockPlayer;
using PokemonInHome.Domain.Results;

namespace PokemonInHome.Api.Endpoints.Friends;

internal static class BlockPlayerEndpoint
{
    public static void Map(IEndpointRouteBuilder friends) => friends
        .MapPost("/", Handle)
        .WithName("BlockPlayer")
        .WithSummary("Block a trainer. It ends the friendship, and hides their words in groups.")
        .ProducesValidationProblem()
        .ProducesProblem(StatusCodes.Status404NotFound);

    private static async Task<Results<NoContent, ProblemHttpResult>> Handle(
        TrainerRequest request, ICommandHandler<BlockPlayerCommand, Success> handler, CancellationToken cancellationToken) =>
        (await handler.Handle(new BlockPlayerCommand(request.TrainerName), cancellationToken)).ToNoContent();
}
