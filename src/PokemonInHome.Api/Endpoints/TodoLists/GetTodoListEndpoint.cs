using Microsoft.AspNetCore.Http.HttpResults;
using PokemonInHome.Api.Http;
using PokemonInHome.Application.Abstractions.Messaging;
using PokemonInHome.Application.TodoLists;
using PokemonInHome.Application.TodoLists.GetTodoList;
using PokemonInHome.Domain.TodoLists;

namespace PokemonInHome.Api.Endpoints.TodoLists;

internal static class GetTodoListEndpoint
{
    public static void Map(IEndpointRouteBuilder lists) => lists
        .MapGet("/{id:guid}", Handle)
        .WithName("GetTodoList")
        .WithSummary("Get a list with its items")
        .ProducesProblem(StatusCodes.Status404NotFound);

    private static async Task<Results<Ok<TodoListResponse>, ProblemHttpResult>> Handle(
        Guid id, IQueryHandler<GetTodoListQuery, TodoListResponse> handler, CancellationToken cancellationToken) =>
        (await handler.Handle(new GetTodoListQuery(new TodoListId(id)), cancellationToken)).ToOk();
}
