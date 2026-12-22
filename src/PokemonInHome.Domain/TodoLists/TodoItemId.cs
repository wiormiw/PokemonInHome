namespace PokemonInHome.Domain.TodoLists;

/// <summary>The id of one item. It is unique in the whole system, not only in its list.</summary>
public readonly record struct TodoItemId(Guid Value)
{
    public static TodoItemId New() => new(Guid.CreateVersion7());

    public override string ToString() => Value.ToString();
}
