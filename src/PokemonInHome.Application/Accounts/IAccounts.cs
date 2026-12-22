using System.Security.Claims;
using PokemonInHome.Domain.Players;
using PokemonInHome.Domain.Results;

namespace PokemonInHome.Application.Accounts;

/// <summary>The accounts that players sign in with: email, password and lockout. The host turns a principal into a cookie or tokens.</summary>
public interface IAccounts
{
    /// <summary>Adds the account to the current save. The pipeline saves it together with the player.</summary>
    Task<Result<Success>> CreateAsync(PlayerId id, string email, string password, CancellationToken cancellationToken);

    /// <summary>Checks the password. The answer is the same for an unknown email, a wrong password and a locked account.</summary>
    Task<Result<ClaimsPrincipal>> SignInAsync(string email, string password, CancellationToken cancellationToken);

    /// <summary>A fresh principal for an earlier sign-in, or a refusal when the account changed since then.</summary>
    Task<Result<ClaimsPrincipal>> RenewAsync(ClaimsPrincipal principal, CancellationToken cancellationToken);
}
