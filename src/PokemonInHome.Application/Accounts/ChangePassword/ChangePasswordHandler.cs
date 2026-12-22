using System.Security.Claims;
using PokemonInHome.Application.Abstractions.Identity;
using PokemonInHome.Application.Abstractions.Messaging;
using PokemonInHome.Domain.Results;

namespace PokemonInHome.Application.Accounts.ChangePassword;

internal sealed class ChangePasswordHandler(IAccounts accounts, ICurrentUser user) : ICommandHandler<ChangePasswordCommand, ClaimsPrincipal>
{
    public Task<Result<ClaimsPrincipal>> Handle(ChangePasswordCommand command, CancellationToken cancellationToken) =>
        accounts.ChangePasswordAsync(user.Id, command.Current, command.Password, cancellationToken);
}
