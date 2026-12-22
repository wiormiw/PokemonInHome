using PokemonInHome.Application.Abstractions.Messaging;
using PokemonInHome.Application.Tests.Fakes;
using PokemonInHome.Application.TodoLists;
using PokemonInHome.Application.TodoLists.AddTodoItem;
using PokemonInHome.Application.TodoLists.CompleteTodoItem;
using PokemonInHome.Application.TodoLists.CreateTodoList;
using PokemonInHome.Application.TodoLists.RenameTodoList;
using PokemonInHome.Domain.Results;
using PokemonInHome.Domain.TodoLists;
using PokemonInHome.Domain.Users;

namespace PokemonInHome.Application.Tests.TodoLists;

public sealed class TodoListUseCaseTests : IDisposable
{
    private readonly UseCaseHost _host = new();

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    public void Dispose() => _host.Dispose();

    private async Task<TodoListId> CreateList(string title = "Groceries") =>
        await _host.Get<ICommandHandler<CreateTodoListCommand, IdResponse>>().Handle(new CreateTodoListCommand(title), Ct) switch
        {
            IdResponse created => new TodoListId(created.Id),
            Error error => throw new InvalidOperationException(error.Code),
        };

    [Fact]
    public async Task A_new_list_is_saved_one_time_for_the_current_user()
    {
        var id = await CreateList();

        _host.UnitOfWork.Saves.ShouldBe(1);
        _host.Lists.Lists.ShouldHaveSingleItem().OwnerId.ShouldBe(new UserId("alice"));
        _host.Lists.Lists[0].Id.ShouldBe(id);
    }

    [Fact]
    public async Task A_command_that_is_not_valid_never_reaches_the_handler_and_saves_nothing()
    {
        var result = await _host.Get<ICommandHandler<CreateTodoListCommand, IdResponse>>()
            .Handle(new CreateTodoListCommand("   "), Ct);

        result.Value.ShouldBeOfType<ValidationError>().Errors.Keys.ShouldBe(["title"]);
        _host.Lists.Lists.ShouldBeEmpty();
        _host.UnitOfWork.Saves.ShouldBe(0);
    }

    [Fact]
    public async Task The_list_of_another_user_is_not_found_and_nothing_is_saved()
    {
        var id = await CreateList();
        _host.User.Id = new UserId("mallory");

        var result = await _host.Get<ICommandHandler<RenameTodoListCommand, Success>>()
            .Handle(new RenameTodoListCommand(id, "Mine now"), Ct);

        result.Value.ShouldBeOfType<NotFoundError>().Code.ShouldBe("todo_list.not_found");
        _host.Lists.Lists[0].Title.Value.ShouldBe("Groceries");
        _host.UnitOfWork.Saves.ShouldBe(1);
    }

    [Fact]
    public async Task Completing_the_last_item_leaves_the_event_on_the_aggregate_for_the_outbox()
    {
        var id = await CreateList();
        var added = await _host.Get<ICommandHandler<AddTodoItemCommand, IdResponse>>().Handle(new AddTodoItemCommand(id, "Milk"), Ct);
        var itemId = new TodoItemId(added.Value.ShouldBeOfType<IdResponse>().Id);

        var completed = await _host.Get<ICommandHandler<CompleteTodoItemCommand, Success>>()
            .Handle(new CompleteTodoItemCommand(id, itemId), Ct);

        completed.Value.ShouldBe(Success.Value);
        _host.Lists.Lists[0].DomainEvents.OfType<TodoListCompleted>().ShouldHaveSingleItem().ListId.ShouldBe(id.Value);
        _host.UnitOfWork.Saves.ShouldBe(3);
    }
}
