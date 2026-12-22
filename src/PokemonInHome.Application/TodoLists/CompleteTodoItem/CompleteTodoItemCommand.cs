using PokemonInHome.Application.Abstractions.Messaging;
using PokemonInHome.Domain.Results;
using PokemonInHome.Domain.TodoLists;

namespace PokemonInHome.Application.TodoLists.CompleteTodoItem;

/// <summary>Safe to send two times: the second time nothing changes, and the answer is the same.</summary>
public sealed record CompleteTodoItemCommand(TodoListId ListId, TodoItemId ItemId) : ICommand<Success>;
