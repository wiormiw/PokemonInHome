namespace PokemonInHome.Application.TodoLists;

/// <summary>A list without its items, for list pages.</summary>
public sealed record TodoListSummaryResponse(Guid Id, string Title, int ItemCount, int OpenCount, DateTimeOffset CreatedAt);
