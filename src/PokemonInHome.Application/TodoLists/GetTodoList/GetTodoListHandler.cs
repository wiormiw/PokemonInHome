using PokemonInHome.Application.Abstractions.Identity;
using PokemonInHome.Application.Abstractions.Messaging;
using PokemonInHome.Domain.Results;
using PokemonInHome.Domain.TodoLists;

namespace PokemonInHome.Application.TodoLists.GetTodoList;

internal sealed class GetTodoListHandler(ITodoListQueries queries, ICurrentUser user) : IQueryHandler<GetTodoListQuery, TodoListResponse>
{
    public async Task<Result<TodoListResponse>> Handle(GetTodoListQuery query, CancellationToken cancellationToken) =>
        await queries.GetAsync(query.Id, user.Id, cancellationToken) is { } list ? list : TodoListErrors.NotFound(query.Id);
}
