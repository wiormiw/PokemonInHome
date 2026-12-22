using PokemonInHome.Application.Common.Paging;
using PokemonInHome.Domain.TodoLists;
using PokemonInHome.Domain.Users;

namespace PokemonInHome.Application.TodoLists;

/// <summary>
/// The read side (CQRS): screens read DTOs, not aggregates. Infrastructure implements it with projections and no change tracking.
/// Reads never load an aggregate, so they cannot change one by mistake, and they read only the columns that the screen shows.
/// </summary>
public interface ITodoListQueries
{
    Task<TodoListResponse?> GetAsync(TodoListId id, UserId owner, CancellationToken cancellationToken);

    Task<PagedResponse<TodoListSummaryResponse>> ListAsync(
        UserId owner, int page, int pageSize, string? search, bool includeTotal, CancellationToken cancellationToken);
}
