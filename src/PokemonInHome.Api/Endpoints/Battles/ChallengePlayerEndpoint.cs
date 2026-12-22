using Microsoft.AspNetCore.Http.HttpResults;
using PokemonInHome.Api.Contracts;
using PokemonInHome.Api.Http;
using PokemonInHome.Application.Abstractions.Messaging;
using PokemonInHome.Application.Battles.ChallengePlayer;
using PokemonInHome.Application.Common;

namespace PokemonInHome.Api.Endpoints.Battles;

internal static class ChallengePlayerEndpoint
{
    public static void Map(IEndpointRouteBuilder battles) => battles
        .MapPost("/", Handle)
        .WithName("ChallengePlayer")
        .WithSummary("Challenge another trainer. The challenge is open for 5 minutes.")
        .ProducesValidationProblem()
        .ProducesProblem(StatusCodes.Status404NotFound)
        .ProducesProblem(StatusCodes.Status409Conflict);

    private static async Task<Results<Created<IdResponse>, ProblemHttpResult>> Handle(
        ChallengeRequest request, ICommandHandler<ChallengePlayerCommand, IdResponse> handler, CancellationToken cancellationToken) =>
        (await handler.Handle(new ChallengePlayerCommand(request.Opponent, request.PokemonIds), cancellationToken)).ToCreated(battle => $"/api/battles/{battle.Id}");
}
