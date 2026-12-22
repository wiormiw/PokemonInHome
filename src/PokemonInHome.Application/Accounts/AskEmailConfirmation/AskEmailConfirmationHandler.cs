using PokemonInHome.Application.Abstractions.Identity;
using PokemonInHome.Application.Abstractions.Messaging;
using PokemonInHome.Domain.Results;

namespace PokemonInHome.Application.Accounts.AskEmailConfirmation;

internal sealed class AskEmailConfirmationHandler(IAccounts accounts, ICurrentUser user) : ICommandHandler<AskEmailConfirmationCommand, Success>
{
    public async Task<Result<Success>> Handle(AskEmailConfirmationCommand command, CancellationToken cancellationToken)
    {
        await accounts.MailConfirmationAsync(user.Id, cancellationToken);
        return Success.Value;
    }
}
