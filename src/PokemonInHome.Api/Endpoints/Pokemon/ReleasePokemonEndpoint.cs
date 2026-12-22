using Microsoft.AspNetCore.Http.HttpResults;
using PokemonInHome.Api.Http;
using PokemonInHome.Application.Abstractions.Messaging;
using PokemonInHome.Application.Pokemon.ReleasePokemon;
using PokemonInHome.Domain.Results;

namespace PokemonInHome.Api.Endpoints.Pokemon;

internal static class ReleasePokemonEndpoint
{
    public static void Map(IEndpointRouteBuilder pokemon) => pokemon
        .MapDelete("/{id:guid}", Handle)
        .WithName("ReleasePokemon")
        .WithSummary("Set a Pokémon free. It never comes back, and the last one cannot go.")
        .ProducesProblem(StatusCodes.Status404NotFound)
        .ProducesProblem(StatusCodes.Status409Conflict);

    private static async Task<Results<NoContent, ProblemHttpResult>> Handle(
        Guid id, ICommandHandler<ReleasePokemonCommand, Success> handler, CancellationToken cancellationToken) =>
        (await handler.Handle(new ReleasePokemonCommand(id), cancellationToken)).ToNoContent();
}
