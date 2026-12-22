using Microsoft.AspNetCore.Http.HttpResults;
using PokemonInHome.Api.Contracts;
using PokemonInHome.Api.Http;
using PokemonInHome.Application.Abstractions.Messaging;
using PokemonInHome.Application.Common.Paging;
using PokemonInHome.Application.TodoLists;
using PokemonInHome.Application.TodoLists.ListTodoLists;

namespace PokemonInHome.Api.Endpoints.TodoLists;

internal static class ListTodoListsEndpoint
{
    public static void Map(IEndpointRouteBuilder lists) => lists
        .MapGet("/", Handle)
        .WithName("ListTodoLists")
        .WithSummary("List the lists of the current user, newest first")
        .ProducesValidationProblem();

    private static async Task<Results<Ok<PagedResponse<TodoListSummaryResponse>>, ProblemHttpResult>> Handle(
        [AsParameters] ListTodoListsRequest request,
        IQueryHandler<ListTodoListsQuery, PagedResponse<TodoListSummaryResponse>> handler,
        CancellationToken cancellationToken) =>
        (await handler.Handle(new ListTodoListsQuery(request.Page, request.PageSize, request.Search, request.IncludeTotal), cancellationToken)).ToOk();
}
