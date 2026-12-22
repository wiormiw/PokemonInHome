using PokemonInHome.Domain.Results;

namespace PokemonInHome.Application.Accounts;

/// <summary>All refusals about accounts, in one place. The codes are public API: do not change them.</summary>
public static class AccountErrors
{
    /// <summary>One answer for all causes, so nobody can find out which emails have an account.</summary>
    public static UnauthorizedError SignInFailed => new("account.sign_in_failed", "The sign-in failed. Check the email and the password, or try again later.");

    public static ConflictError EmailTaken => new("account.email_taken", "This email has an account already.");
}
