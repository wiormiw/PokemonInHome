using PokemonInHome.Domain.Abstractions;

namespace PokemonInHome.Domain.TodoLists;

/// <summary>The last open item of the list is done.</summary>
public sealed record TodoListCompleted(Guid ListId, string OwnerId, int ItemCount) : IDomainEvent;
