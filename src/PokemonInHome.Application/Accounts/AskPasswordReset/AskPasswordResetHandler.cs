using PokemonInHome.Application.Abstractions.Messaging;
using PokemonInHome.Domain.Results;

namespace PokemonInHome.Application.Accounts.AskPasswordReset;

internal sealed class AskPasswordResetHandler(IAccounts accounts) : ICommandHandler<AskPasswordResetCommand, Success>
{
    public async Task<Result<Success>> Handle(AskPasswordResetCommand command, CancellationToken cancellationToken)
    {
        await accounts.MailPasswordResetAsync(command.Email, cancellationToken);
        // The same answer for an unknown address.
        return Success.Value;
    }
}
