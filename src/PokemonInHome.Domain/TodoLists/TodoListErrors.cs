using PokemonInHome.Domain.Results;

namespace PokemonInHome.Domain.TodoLists;

/// <summary>All refusals of the todo list aggregate, in one place. The codes are public API: do not change them.</summary>
public static class TodoListErrors
{
    public static NotFoundError NotFound(TodoListId id) => new("todo_list.not_found", $"No todo list has id '{id}'.");

    public static NotFoundError ItemNotFound(TodoItemId id) => new("todo_item.not_found", $"The list has no item with id '{id}'.");

    public static ValidationError Full => ValidationError.For("title", $"A list holds at most {TodoList.MaxItems} items.");
}
