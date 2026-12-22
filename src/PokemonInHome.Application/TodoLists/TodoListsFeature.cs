using PokemonInHome.Application.Common.Paging;
using PokemonInHome.Application.Events;
using PokemonInHome.Application.Pipeline;
using PokemonInHome.Application.TodoLists.AddTodoItem;
using PokemonInHome.Application.TodoLists.CompleteTodoItem;
using PokemonInHome.Application.TodoLists.CreateTodoList;
using PokemonInHome.Application.TodoLists.DeleteTodoList;
using PokemonInHome.Application.TodoLists.GetTodoList;
using PokemonInHome.Application.TodoLists.ListTodoLists;
using PokemonInHome.Application.TodoLists.OnTodoListCompleted;
using PokemonInHome.Application.TodoLists.RenameTodoList;
using PokemonInHome.Domain.Results;
using PokemonInHome.Domain.TodoLists;

namespace PokemonInHome.Application.TodoLists;

/// <summary>Todo lists: each user has their own lists. A new use case needs one line here.</summary>
internal static class TodoListsFeature
{
    public static void AddServices(IServiceCollection services)
    {
        services.AddValidator<CreateTodoListCommand, CreateTodoListCommandValidator>();
        services.AddValidator<RenameTodoListCommand, RenameTodoListCommandValidator>();
        services.AddValidator<AddTodoItemCommand, AddTodoItemCommandValidator>();
        services.AddValidator<ListTodoListsQuery, ListTodoListsQueryValidator>();

        services.AddCommand<CreateTodoListCommand, IdResponse, CreateTodoListHandler>();
        services.AddQuery<ListTodoListsQuery, PagedResponse<TodoListSummaryResponse>, ListTodoListsHandler>();
        services.AddQuery<GetTodoListQuery, TodoListResponse, GetTodoListHandler>();
        services.AddCommand<RenameTodoListCommand, Success, RenameTodoListHandler>();
        services.AddCommand<AddTodoItemCommand, IdResponse, AddTodoItemHandler>();
        services.AddCommand<CompleteTodoItemCommand, Success, CompleteTodoItemHandler>();
        services.AddCommand<DeleteTodoListCommand, Success, DeleteTodoListHandler>();

        services.AddDomainEvent<TodoItemCompleted>();
        services.AddDomainEventHandler<TodoListCompleted, TodoListCompletedHandler>();
    }
}
