using PokemonInHome.Domain.Abstractions;

namespace PokemonInHome.Domain.TodoLists;

public sealed record TodoItemCompleted(Guid ListId, Guid ItemId, DateTimeOffset CompletedAt) : IDomainEvent;
