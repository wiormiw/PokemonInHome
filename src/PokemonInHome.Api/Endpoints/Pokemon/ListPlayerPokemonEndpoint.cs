using Microsoft.AspNetCore.Http.HttpResults;
using PokemonInHome.Api.Contracts;
using PokemonInHome.Api.Http;
using PokemonInHome.Application.Abstractions.Messaging;
using PokemonInHome.Application.Common.Paging;
using PokemonInHome.Application.Pokemon;
using PokemonInHome.Application.Pokemon.ListPlayerPokemon;

namespace PokemonInHome.Api.Endpoints.Pokemon;

internal static class ListPlayerPokemonEndpoint
{
    public static void Map(IEndpointRouteBuilder api) => api
        .MapGet("/players/{trainerName}/pokemon", Handle)
        .WithTags("Pokemon")
        .WithName("ListPlayerPokemon")
        .WithSummary("The collection of another player, newest first. The name ignores case. search: letters of the name or the nickname, or the word shiny.")
        .ProducesValidationProblem()
        .ProducesProblem(StatusCodes.Status404NotFound);

    private static async Task<Results<Ok<PagedResponse<PokemonResponse>>, ProblemHttpResult>> Handle(
        string trainerName, [AsParameters] PageRequest page,
        IQueryHandler<ListPlayerPokemonQuery, PagedResponse<PokemonResponse>> handler, CancellationToken cancellationToken, string? search = null) =>
        (await handler.Handle(new ListPlayerPokemonQuery(trainerName, page.Page, page.PageSize, search), cancellationToken)).ToOk();
}
