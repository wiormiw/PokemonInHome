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

    Task<Result<AccountResponse>> GetAsync(PlayerId id, CancellationToken cancellationToken);

    /// <summary>Needs the old password. The answer is a fresh principal, because all earlier sign-ins end.</summary>
    Task<Result<ClaimsPrincipal>> ChangePasswordAsync(PlayerId id, string current, string password, CancellationToken cancellationToken);

    /// <summary>Needs a token from an email. It also confirms the address, opens a locked account, and ends all sign-ins.</summary>
    Task<Result<Success>> ResetPasswordAsync(PlayerId id, string token, string password, CancellationToken cancellationToken);

    Task<Result<Success>> ConfirmEmailAsync(PlayerId id, string token, CancellationToken cancellationToken);

    /// <summary>Adds an email to the current save. An address without an account gets none.</summary>
    Task MailPasswordResetAsync(string email, CancellationToken cancellationToken);

    /// <summary>Adds an email to the current save, unless the address is confirmed already.</summary>
    Task MailConfirmationAsync(PlayerId id, CancellationToken cancellationToken);

    /// <summary>Wrong ones count for the lockout.</summary>
    Task<Result<Success>> CheckPasswordAsync(PlayerId id, string password, CancellationToken cancellationToken);

    /// <summary>Deletes the account in the current save. The email is free again.</summary>
    Task DeleteAsync(PlayerId id, CancellationToken cancellationToken);

    Task<IReadOnlyDictionary<PlayerId, PlayerAccount>> ListAsync(PlayerId[] players, CancellationToken cancellationToken);

    Task<PlayerId?> FindByEmailAsync(string email, CancellationToken cancellationToken);

    /// <summary>Also ends all sign-ins: a browser after one minute at most, an app when its token of 15 minutes ends. Null ends the suspension.</summary>
    Task SuspendAsync(PlayerId id, Suspension? suspension, CancellationToken cancellationToken);
}
