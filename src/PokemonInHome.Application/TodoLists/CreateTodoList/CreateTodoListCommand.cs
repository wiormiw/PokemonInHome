using PokemonInHome.Application.Abstractions.Messaging;

namespace PokemonInHome.Application.TodoLists.CreateTodoList;

public sealed record CreateTodoListCommand(string Title) : ICommand<IdResponse>;
