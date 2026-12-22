using Microsoft.AspNetCore.Http.HttpResults;
using PokemonInHome.Api.Contracts;
using PokemonInHome.Api.Http;
using PokemonInHome.Application.Abstractions.Messaging;
using PokemonInHome.Application.Pokemon.GiftPokemon;
using PokemonInHome.Domain.Results;

namespace PokemonInHome.Api.Endpoints.Pokemon;

internal static class GiftPokemonEndpoint
{
    public static void Map(IEndpointRouteBuilder pokemon) => pokemon
        .MapPost("/{id:guid}/gift", Handle)
        .WithName("GiftPokemon")
        .WithSummary("Give a Pokémon to another trainer, at once and for nothing. The last one cannot go.")
        .ProducesValidationProblem()
        .ProducesProblem(StatusCodes.Status404NotFound)
        .ProducesProblem(StatusCodes.Status409Conflict);

    private static async Task<Results<NoContent, ProblemHttpResult>> Handle(
        Guid id, GiftRequest request, ICommandHandler<GiftPokemonCommand, Success> handler, CancellationToken cancellationToken) =>
        (await handler.Handle(new GiftPokemonCommand(id, request.TrainerName), cancellationToken)).ToNoContent();
}
