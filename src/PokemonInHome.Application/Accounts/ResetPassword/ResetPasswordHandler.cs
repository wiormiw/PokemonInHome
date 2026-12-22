using PokemonInHome.Application.Abstractions.Messaging;
using PokemonInHome.Domain.Players;
using PokemonInHome.Domain.Results;

namespace PokemonInHome.Application.Accounts.ResetPassword;

internal sealed class ResetPasswordHandler(IAccounts accounts) : ICommandHandler<ResetPasswordCommand, Success>
{
    public Task<Result<Success>> Handle(ResetPasswordCommand command, CancellationToken cancellationToken) =>
        accounts.ResetPasswordAsync(new PlayerId(command.Id), command.Token, command.Password, cancellationToken);
}
