using Microsoft.AspNetCore.Http.HttpResults;
using PokemonInHome.Api.Contracts;
using PokemonInHome.Api.Http;
using PokemonInHome.Application.Abstractions.Messaging;
using PokemonInHome.Application.Pokemon.RenamePokemon;
using PokemonInHome.Domain.Results;

namespace PokemonInHome.Api.Endpoints.Pokemon;

internal static class RenamePokemonEndpoint
{
    public static void Map(IEndpointRouteBuilder pokemon) => pokemon
        .MapPut("/{id:guid}/nickname", Handle)
        .WithName("RenamePokemon")
        .WithSummary("Give a nickname, or remove it")
        .ProducesValidationProblem()
        .ProducesProblem(StatusCodes.Status404NotFound);

    private static async Task<Results<NoContent, ProblemHttpResult>> Handle(
        Guid id, NicknameRequest request, ICommandHandler<RenamePokemonCommand, Success> handler, CancellationToken cancellationToken) =>
        (await handler.Handle(new RenamePokemonCommand(id, request.Nickname), cancellationToken)).ToNoContent();
}
