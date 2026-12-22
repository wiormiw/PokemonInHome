using PokemonInHome.Application.Abstractions.Messaging;
using PokemonInHome.Domain.Results;
using PokemonInHome.Domain.TodoLists;

namespace PokemonInHome.Application.TodoLists.DeleteTodoList;

public sealed record DeleteTodoListCommand(TodoListId Id) : ICommand<Success>;
