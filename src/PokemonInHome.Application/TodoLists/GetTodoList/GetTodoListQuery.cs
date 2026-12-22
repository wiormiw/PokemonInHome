using PokemonInHome.Application.Abstractions.Messaging;
using PokemonInHome.Domain.TodoLists;

namespace PokemonInHome.Application.TodoLists.GetTodoList;

public sealed record GetTodoListQuery(TodoListId Id) : IQuery<TodoListResponse>;
