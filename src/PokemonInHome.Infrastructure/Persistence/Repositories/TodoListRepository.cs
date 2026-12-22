using Microsoft.EntityFrameworkCore;
using PokemonInHome.Domain.TodoLists;
using PokemonInHome.Domain.Users;

namespace PokemonInHome.Infrastructure.Persistence.Repositories;

/// <summary>Loads and stores whole aggregates. The owned items load with the list, so the aggregate is always complete.</summary>
internal sealed class TodoListRepository(AppDbContext db) : ITodoListRepository
{
    public Task<TodoList?> GetAsync(TodoListId id, UserId owner, CancellationToken cancellationToken) =>
        db.TodoLists.SingleOrDefaultAsync(list => list.Id == id && list.OwnerId == owner, cancellationToken);

    public void Add(TodoList list) => db.TodoLists.Add(list);

    public void Remove(TodoList list) => db.TodoLists.Remove(list);
}
