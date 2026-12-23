using Microsoft.AspNetCore.Http.HttpResults;
using PokemonInHome.Api.Contracts;
using PokemonInHome.Api.Http;
using PokemonInHome.Application.Abstractions.Messaging;
using PokemonInHome.Application.Common.Paging;
using PokemonInHome.Application.Pokemon;
using PokemonInHome.Application.Pokemon.ListMyPokemon;

namespace PokemonInHome.Api.Endpoints.Pokemon;

internal static class ListMyPokemonEndpoint
{
    public static void Map(IEndpointRouteBuilder pokemon) => pokemon
        .MapGet("/", Handle)
        .WithName("ListMyPokemon")
        .WithSummary("My collection, newest first. forBattle=true: the last team first, then the ones that fight most often. search: letters of the name or the nickname, or the word shiny.")
        .ProducesValidationProblem();

    private static async Task<Results<Ok<PagedResponse<PokemonResponse>>, ProblemHttpResult>> Handle(
        [AsParameters] PageRequest page, IQueryHandler<ListMyPokemonQuery, PagedResponse<PokemonResponse>> handler, CancellationToken cancellationToken, bool forBattle = false, string? search = null) =>
        (await handler.Handle(new ListMyPokemonQuery(page.Page, page.PageSize, forBattle, search), cancellationToken)).ToOk();
}
