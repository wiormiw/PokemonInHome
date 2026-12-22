using PokemonInHome.Domain.TodoLists;
using PokemonInHome.Domain.Users;

namespace PokemonInHome.Application.Tests.Fakes;

internal sealed class FakeTodoListRepository : ITodoListRepository
{
    public List<TodoList> Lists { get; } = [];

    public Task<TodoList?> GetAsync(TodoListId id, UserId owner, CancellationToken cancellationToken) =>
        Task.FromResult(Lists.Find(list => list.Id == id && list.IsOwnedBy(owner)));

    public void Add(TodoList list) => Lists.Add(list);

    public void Remove(TodoList list) => Lists.Remove(list);
}
