using Microsoft.AspNetCore.Http.HttpResults;
using PokemonInHome.Api.Http;
using PokemonInHome.Application.Abstractions.Messaging;
using PokemonInHome.Application.TodoLists.DeleteTodoList;
using PokemonInHome.Domain.Results;
using PokemonInHome.Domain.TodoLists;

namespace PokemonInHome.Api.Endpoints.TodoLists;

internal static class DeleteTodoListEndpoint
{
    public static void Map(IEndpointRouteBuilder lists) => lists
        .MapDelete("/{id:guid}", Handle)
        .WithName("DeleteTodoList")
        .WithSummary("Delete a list and its items")
        .ProducesProblem(StatusCodes.Status404NotFound);

    private static async Task<Results<NoContent, ProblemHttpResult>> Handle(
        Guid id, ICommandHandler<DeleteTodoListCommand, Success> handler, CancellationToken cancellationToken) =>
        (await handler.Handle(new DeleteTodoListCommand(new TodoListId(id)), cancellationToken)).ToNoContent();
}
