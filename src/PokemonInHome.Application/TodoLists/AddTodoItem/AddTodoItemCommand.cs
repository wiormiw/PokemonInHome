using PokemonInHome.Application.Abstractions.Messaging;
using PokemonInHome.Domain.TodoLists;

namespace PokemonInHome.Application.TodoLists.AddTodoItem;

public sealed record AddTodoItemCommand(TodoListId ListId, string Title) : ICommand<IdResponse>;
