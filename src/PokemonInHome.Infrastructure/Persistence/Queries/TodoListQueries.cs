using Microsoft.EntityFrameworkCore;
using PokemonInHome.Application.Common.Paging;
using PokemonInHome.Application.TodoLists;
using PokemonInHome.Domain.TodoLists;
using PokemonInHome.Domain.Users;

namespace PokemonInHome.Infrastructure.Persistence.Queries;

/// <summary>The read side: no tracking, and projections to DTOs (tip 10.03). The owner is part of every query (tip 19.05).</summary>
internal sealed class TodoListQueries(AppDbContext db) : ITodoListQueries
{
    public async Task<TodoListResponse?> GetAsync(TodoListId id, UserId owner, CancellationToken cancellationToken)
    {
        // One aggregate: load it without tracking and map it in memory.
        var list = await db.TodoLists.AsNoTracking().SingleOrDefaultAsync(l => l.Id == id && l.OwnerId == owner, cancellationToken);
        return list is null ? null : new TodoListResponse(
            list.Id.Value, list.Title.Value, list.IsDone, list.Version, list.CreatedAt, list.UpdatedAt,
            [.. list.Items.Select(item => new TodoItemResponse(item.Id.Value, item.Title.Value, item.IsDone, item.CompletedAt))]);
    }

    public async Task<PagedResponse<TodoListSummaryResponse>> ListAsync(
        UserId owner, int page, int pageSize, string? search, bool includeTotal, CancellationToken cancellationToken)
    {
        var lists = db.TodoLists.AsNoTracking().Where(list => list.OwnerId == owner);
        if (!string.IsNullOrEmpty(search))
            lists = lists.Where(list => EF.Functions.ILike(list.Title.Value, $"%{Escape(search)}%", "\\"));

        int? total = includeTotal ? await lists.CountAsync(cancellationToken) : null;
        var items = await lists
            .OrderByDescending(list => list.CreatedAt).ThenBy(list => list.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(list => new TodoListSummaryResponse(
                list.Id.Value, list.Title.Value, list.Items.Count, list.Items.Count(item => item.CompletedAt == null), list.CreatedAt))
            .ToListAsync(cancellationToken);
        return new PagedResponse<TodoListSummaryResponse>(items, page, pageSize, total);
    }

    /// <summary>The text is a value, not a pattern: <c>%</c> and <c>_</c> from the user match themselves.</summary>
    private static string Escape(string text) => text.Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_");
}
