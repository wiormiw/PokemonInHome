using PokemonInHome.Application.Abstractions.Messaging;
using PokemonInHome.Application.Common.Paging;

namespace PokemonInHome.Application.TodoLists.ListTodoLists;

public sealed record ListTodoListsQuery(int Page, int PageSize, string? Search, bool IncludeTotal) : IQuery<PagedResponse<TodoListSummaryResponse>>;
