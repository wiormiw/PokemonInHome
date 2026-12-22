using PokemonInHome.Application.Abstractions.Identity;
using PokemonInHome.Application.Abstractions.Messaging;
using PokemonInHome.Domain.Results;
using PokemonInHome.Domain.TodoLists;

namespace PokemonInHome.Application.TodoLists.CompleteTodoItem;

internal sealed class CompleteTodoItemHandler(ITodoListRepository lists, ICurrentUser user, TimeProvider clock)
    : ICommandHandler<CompleteTodoItemCommand, Success>
{
    public async Task<Result<Success>> Handle(CompleteTodoItemCommand command, CancellationToken cancellationToken) =>
        await lists.GetAsync(command.ListId, user.Id, cancellationToken) is { } list
            ? list.CompleteItem(command.ItemId, clock.GetUtcNow())
            : TodoListErrors.NotFound(command.ListId);
}
