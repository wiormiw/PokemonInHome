using Microsoft.AspNetCore.Http.HttpResults;
using PokemonInHome.Api.Http;
using PokemonInHome.Application.Abstractions.Messaging;
using PokemonInHome.Application.Encounters;
using PokemonInHome.Application.Encounters.ThrowBall;

namespace PokemonInHome.Api.Endpoints.Encounters;

internal static class ThrowBallEndpoint
{
    public static void Map(IEndpointRouteBuilder encounters) => encounters
        .MapPost("/{id:guid}/throws", Handle)
        .WithName("ThrowBall")
        .WithSummary("Throw a ball. The outcome is Missed, Fled or Caught.")
        .ProducesProblem(StatusCodes.Status404NotFound)
        .ProducesProblem(StatusCodes.Status409Conflict);

    private static async Task<Results<Ok<ThrowResponse>, ProblemHttpResult>> Handle(
        Guid id, ICommandHandler<ThrowBallCommand, ThrowResponse> handler, CancellationToken cancellationToken) =>
        (await handler.Handle(new ThrowBallCommand(id), cancellationToken)).ToOk();
}
