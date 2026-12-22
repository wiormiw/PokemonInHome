using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using PokemonInHome.Application.Accounts;
using PokemonInHome.Domain.Results;
using PokemonInHome.Infrastructure.Persistence;

namespace PokemonInHome.Infrastructure.Identity;

internal static class IdentityWork
{
    /// <summary>The store only tracks the change. The command pipeline saves it together with everything else in one transaction.</summary>
    public static async Task<IdentityResult> TrackedAsync(this IUserStore<AppUser> store, Func<Task<IdentityResult>> change)
    {
        var tracking = (UserOnlyStore<AppUser, AppDbContext, Guid, IdentityUserClaim<Guid>, IdentityUserLogin<Guid>, IdentityUserToken<Guid>>)store;
        tracking.AutoSaveChanges = false;
        try
        {
            return await change();
        }
        finally
        {
            tracking.AutoSaveChanges = true;
        }
    }

    public static Error ToError(this IdentityResult result)
    {
        var all = result.Errors.ToList();
        if (all.Exists(error => error.Code is nameof(IdentityErrorDescriber.DuplicateEmail) or nameof(IdentityErrorDescriber.DuplicateUserName)))
            return AccountErrors.EmailTaken;
        if (all.Exists(error => error.Code is nameof(IdentityErrorDescriber.InvalidToken))) return AccountErrors.LinkExpired;
        return new ValidationError(all
            .GroupBy(error => error.Code.StartsWith("Password", StringComparison.Ordinal) ? "password" : "email")
            .ToDictionary(group => group.Key, group => group.Select(error => error.Description).ToArray()));
    }
}
