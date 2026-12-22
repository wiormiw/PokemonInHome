using System.Security.Claims;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using PokemonInHome.Application.Accounts;
using PokemonInHome.Domain.Players;
using PokemonInHome.Domain.Results;
using PokemonInHome.Infrastructure.Persistence;

namespace PokemonInHome.Infrastructure.Identity;

/// <summary>Accounts with ASP.NET Core Identity.</summary>
internal sealed class Accounts(
    UserManager<AppUser> users,
    SignInManager<AppUser> signIn,
    IUserStore<AppUser> store,
    IPasswordHasher<AppUser> hasher) : IAccounts
{
    public async Task<Result<Success>> CreateAsync(PlayerId id, string email, string password, CancellationToken cancellationToken)
    {
        // The store only tracks the user here. The command pipeline saves the user and the player in one transaction.
        var tracking = (UserOnlyStore<AppUser, AppDbContext, Guid, IdentityUserClaim<Guid>, IdentityUserLogin<Guid>, IdentityUserToken<Guid>>)store;
        tracking.AutoSaveChanges = false;
        try
        {
            var result = await users.CreateAsync(new AppUser { Id = id.Value, Email = email, UserName = email }, password);
            return result.Succeeded ? Success.Value : Refusal(result.Errors);
        }
        finally
        {
            tracking.AutoSaveChanges = true;
        }
    }

    public async Task<Result<ClaimsPrincipal>> SignInAsync(string email, string password, CancellationToken cancellationToken)
    {
        // Postgres refuses a zero character, and no account can have one.
        if (email.Contains('\0') || await users.FindByEmailAsync(email) is not { } user)
        {
            // The same work as for a real account, so the response time does not show which emails exist.
            hasher.HashPassword(new AppUser(), password);
            return AccountErrors.SignInFailed;
        }
        var result = await signIn.CheckPasswordSignInAsync(user, password, lockoutOnFailure: true);
        return result.Succeeded ? await signIn.CreateUserPrincipalAsync(user) : AccountErrors.SignInFailed;
    }

    public async Task<Result<ClaimsPrincipal>> RenewAsync(ClaimsPrincipal principal, CancellationToken cancellationToken) =>
        await signIn.ValidateSecurityStampAsync(principal) is { } user ? await signIn.CreateUserPrincipalAsync(user) : AccountErrors.SignInFailed;

    private static Error Refusal(IEnumerable<IdentityError> errors)
    {
        var all = errors.ToList();
        if (all.Exists(error => error.Code is nameof(IdentityErrorDescriber.DuplicateEmail) or nameof(IdentityErrorDescriber.DuplicateUserName)))
            return AccountErrors.EmailTaken;
        return new ValidationError(all
            .GroupBy(error => error.Code.StartsWith("Password", StringComparison.Ordinal) ? "password" : "email")
            .ToDictionary(group => group.Key, group => group.Select(error => error.Description).ToArray()));
    }
}
