using PokemonInHome.Application.Abstractions.Messaging;
using PokemonInHome.Domain.Players;
using PokemonInHome.Domain.Results;

namespace PokemonInHome.Application.Accounts.ConfirmEmail;

internal sealed class ConfirmEmailHandler(IAccounts accounts) : ICommandHandler<ConfirmEmailCommand, Success>
{
    public Task<Result<Success>> Handle(ConfirmEmailCommand command, CancellationToken cancellationToken) =>
        accounts.ConfirmEmailAsync(new PlayerId(command.Id), command.Token, cancellationToken);
}
