using PokemonInHome.Application.Abstractions.Identity;
using PokemonInHome.Application.Abstractions.Messaging;
using PokemonInHome.Domain.Results;
using PokemonInHome.Domain.TodoLists;

namespace PokemonInHome.Application.TodoLists.RenameTodoList;

internal sealed class RenameTodoListHandler(ITodoListRepository lists, ICurrentUser user) : ICommandHandler<RenameTodoListCommand, Success>
{
    public async Task<Result<Success>> Handle(RenameTodoListCommand command, CancellationToken cancellationToken) =>
        Title.Create(command.Title) switch
        {
            Title title => await Rename(command.Id, title, cancellationToken),
            Error error => error,
        };

    private async Task<Result<Success>> Rename(TodoListId id, Title title, CancellationToken cancellationToken)
    {
        if (await lists.GetAsync(id, user.Id, cancellationToken) is not { } list) return TodoListErrors.NotFound(id);

        list.Rename(title);
        return Success.Value;
    }
}
