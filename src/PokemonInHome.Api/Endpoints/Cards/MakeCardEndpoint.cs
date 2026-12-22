using Microsoft.AspNetCore.Http.HttpResults;
using PokemonInHome.Api.Http;
using PokemonInHome.Application.Abstractions.Messaging;
using PokemonInHome.Application.Cards.MakeCard;

namespace PokemonInHome.Api.Endpoints.Cards;

internal static class MakeCardEndpoint
{
    public static void Map(IEndpointRouteBuilder pokemon) => pokemon
        .MapPost("/{id:guid}/card", Handle)
        .WithName("MakeCard")
        .WithSummary("The code for the picture of a Pokémon. One Pokémon has one code, so a second call gives the same.")
        .ProducesProblem(StatusCodes.Status404NotFound);

    private static async Task<Results<Ok<CardCodeResponse>, ProblemHttpResult>> Handle(
        Guid id, ICommandHandler<MakeCardCommand, CardCodeResponse> handler, CancellationToken cancellationToken) =>
        (await handler.Handle(new MakeCardCommand(id), cancellationToken)).ToOk();
}
