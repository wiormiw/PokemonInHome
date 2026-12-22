using PokemonInHome.Application.Abstractions.Identity;
using PokemonInHome.Application.Abstractions.Messaging;
using PokemonInHome.Domain.Results;

namespace PokemonInHome.Application.Accounts.DeleteAccount;

internal sealed class DeleteAccountHandler(IAccounts accounts, PlayerEraser eraser, ICurrentUser user) : ICommandHandler<DeleteAccountCommand, Success>
{
    public async Task<Result<Success>> Handle(DeleteAccountCommand command, CancellationToken cancellationToken) =>
        await accounts.CheckPasswordAsync(user.Id, command.Password, cancellationToken) is Error refused ? refused : await eraser.EraseAsync(user.Id, cancellationToken);
}
