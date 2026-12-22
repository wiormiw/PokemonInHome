using PokemonInHome.Application.Abstractions.Messaging;
using PokemonInHome.Domain.Results;
using PokemonInHome.Domain.TodoLists;

namespace PokemonInHome.Application.TodoLists.RenameTodoList;

public sealed record RenameTodoListCommand(TodoListId Id, string Title) : ICommand<Success>;
