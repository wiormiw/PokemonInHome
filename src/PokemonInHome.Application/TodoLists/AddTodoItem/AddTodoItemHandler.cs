using PokemonInHome.Application.Abstractions.Identity;
using PokemonInHome.Application.Abstractions.Messaging;
using PokemonInHome.Domain.Results;
using PokemonInHome.Domain.TodoLists;

namespace PokemonInHome.Application.TodoLists.AddTodoItem;

internal sealed class AddTodoItemHandler(ITodoListRepository lists, ICurrentUser user) : ICommandHandler<AddTodoItemCommand, IdResponse>
{
    public async Task<Result<IdResponse>> Handle(AddTodoItemCommand command, CancellationToken cancellationToken) =>
        Title.Create(command.Title) switch
        {
            Title title => await Add(command.ListId, title, cancellationToken),
            Error error => error,
        };

    private async Task<Result<IdResponse>> Add(TodoListId listId, Title title, CancellationToken cancellationToken)
    {
        if (await lists.GetAsync(listId, user.Id, cancellationToken) is not { } list) return TodoListErrors.NotFound(listId);

        return list.AddItem(title) switch
        {
            TodoItem item => new IdResponse(item.Id.Value),
            Error error => error,
        };
    }
}
