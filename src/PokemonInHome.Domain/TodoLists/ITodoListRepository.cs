using PokemonInHome.Domain.Users;

namespace PokemonInHome.Domain.TodoLists;

/// <summary>
/// The collection of all todo lists, as the domain sees it. It loads and stores whole aggregates, never parts of them.
/// The owner is part of every lookup, so code cannot load the list of another user by mistake (tip 19.05).
/// Reads for screens do not use it: they use a query service that returns DTOs (CQRS).
/// </summary>
public interface ITodoListRepository
{
    /// <returns>The list with all its items, or null when it does not exist or has a different owner.</returns>
    Task<TodoList?> GetAsync(TodoListId id, UserId owner, CancellationToken cancellationToken);

    void Add(TodoList list);

    void Remove(TodoList list);
}
