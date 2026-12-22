using PokemonInHome.Api.Endpoints.TodoLists;

namespace PokemonInHome.Api.Endpoints;

/// <summary>All HTTP endpoints under <c>/api</c>, in a list that you write by hand. A new endpoint needs one line here.</summary>
internal static class ApiEndpoints
{
    public static IEndpointRouteBuilder MapApiEndpoints(this IEndpointRouteBuilder app)
    {
        var api = app.MapGroup("/api");

        var todoLists = api.MapGroup("/todo-lists").WithTags("Todo lists");
        CreateTodoListEndpoint.Map(todoLists);
        ListTodoListsEndpoint.Map(todoLists);
        GetTodoListEndpoint.Map(todoLists);
        RenameTodoListEndpoint.Map(todoLists);
        DeleteTodoListEndpoint.Map(todoLists);
        AddTodoItemEndpoint.Map(todoLists);
        CompleteTodoItemEndpoint.Map(todoLists);
        return app;
    }
}
