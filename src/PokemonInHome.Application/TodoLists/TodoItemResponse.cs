namespace PokemonInHome.Application.TodoLists;

public sealed record TodoItemResponse(Guid Id, string Title, bool IsDone, DateTimeOffset? CompletedAt);
