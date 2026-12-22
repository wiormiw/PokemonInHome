using Microsoft.AspNetCore.Http.HttpResults;
using PokemonInHome.Api.Contracts;
using PokemonInHome.Api.Http;
using PokemonInHome.Application.Abstractions.Messaging;
using PokemonInHome.Application.TodoLists.RenameTodoList;
using PokemonInHome.Domain.Results;
using PokemonInHome.Domain.TodoLists;

namespace PokemonInHome.Api.Endpoints.TodoLists;

internal static class RenameTodoListEndpoint
{
    public static void Map(IEndpointRouteBuilder lists) => lists
        .MapPut("/{id:guid}", Handle)
        .WithName("RenameTodoList")
        .WithSummary("Change the title of a list")
        .ProducesValidationProblem()
        .ProducesProblem(StatusCodes.Status404NotFound)
        .ProducesProblem(StatusCodes.Status409Conflict);

    private static async Task<Results<NoContent, ProblemHttpResult>> Handle(
        Guid id, TitleRequest request, ICommandHandler<RenameTodoListCommand, Success> handler, CancellationToken cancellationToken) =>
        (await handler.Handle(new RenameTodoListCommand(new TodoListId(id), request.Title), cancellationToken)).ToNoContent();
}
