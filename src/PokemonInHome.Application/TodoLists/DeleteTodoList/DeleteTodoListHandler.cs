using PokemonInHome.Application.Abstractions.Identity;
using PokemonInHome.Application.Abstractions.Messaging;
using PokemonInHome.Domain.Results;
using PokemonInHome.Domain.TodoLists;

namespace PokemonInHome.Application.TodoLists.DeleteTodoList;

/// <summary>The aggregate loads first, so a rule about deletes (or a "deleted" event) has one place to live.</summary>
internal sealed class DeleteTodoListHandler(ITodoListRepository lists, ICurrentUser user) : ICommandHandler<DeleteTodoListCommand, Success>
{
    public async Task<Result<Success>> Handle(DeleteTodoListCommand command, CancellationToken cancellationToken)
    {
        if (await lists.GetAsync(command.Id, user.Id, cancellationToken) is not { } list) return TodoListErrors.NotFound(command.Id);

        lists.Remove(list);
        return Success.Value;
    }
}
