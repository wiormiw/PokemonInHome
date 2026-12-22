using PokemonInHome.Application.Abstractions.Identity;
using PokemonInHome.Application.Abstractions.Messaging;
using PokemonInHome.Application.Common.Paging;
using PokemonInHome.Domain.Results;

namespace PokemonInHome.Application.TodoLists.ListTodoLists;

internal sealed class ListTodoListsHandler(ITodoListQueries queries, ICurrentUser user)
    : IQueryHandler<ListTodoListsQuery, PagedResponse<TodoListSummaryResponse>>
{
    public async Task<Result<PagedResponse<TodoListSummaryResponse>>> Handle(ListTodoListsQuery query, CancellationToken cancellationToken) =>
        await queries.ListAsync(user.Id, query.Page, query.PageSize, query.Search?.Trim(), query.IncludeTotal, cancellationToken);
}
