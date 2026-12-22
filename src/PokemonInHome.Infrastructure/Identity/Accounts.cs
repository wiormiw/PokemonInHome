using System.Security.Claims;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using PokemonInHome.Application.Accounts;
using PokemonInHome.Domain.Players;
using PokemonInHome.Domain.Results;
using PokemonInHome.Infrastructure.Mail;
using PokemonInHome.Infrastructure.Persistence;

namespace PokemonInHome.Infrastructure.Identity;

/// <summary>Accounts with ASP.NET Core Identity.</summary>
internal sealed class Accounts(
    UserManager<AppUser> users,
    SignInManager<AppUser> signIn,
    IUserStore<AppUser> store,
    IPasswordHasher<AppUser> hasher,
    AppDbContext db,
    IOptions<MailOptions> mail,
    TimeProvider clock) : IAccounts
{
    /// <summary>Two emails of one kind have at least this time between them, so nobody can fill the mailbox of somebody else.</summary>
    private static readonly TimeSpan Quiet = TimeSpan.FromMinutes(2);

    public async Task<Result<Success>> CreateAsync(PlayerId id, string email, string password, CancellationToken cancellationToken)
    {
        var result = await store.TrackedAsync(() => users.CreateAsync(new AppUser { Id = id.Value, Email = email, UserName = email }, password));
        if (!result.Succeeded) return result.ToError();
        await MailAsync(id.Value, MailKind.ConfirmEmail, cancellationToken);
        return Success.Value;
    }

    public async Task<Result<AccountResponse>> GetAsync(PlayerId id, CancellationToken cancellationToken) =>
        await users.FindByIdAsync($"{id.Value}") is { } user ? new AccountResponse(user.Email!, user.EmailConfirmed) : AccountErrors.SignInFailed;

    public async Task<Result<ClaimsPrincipal>> ChangePasswordAsync(PlayerId id, string current, string password, CancellationToken cancellationToken)
    {
        if (await users.FindByIdAsync($"{id.Value}") is not { } user) return AccountErrors.SignInFailed;
        // The answer is a fresh sign-in, so without this a suspended player gets back in.
        if (SuspensionOf(user) is { } suspension) return AccountErrors.Suspended(suspension);
        // It counts the wrong ones. Without that, a stolen session could guess the password.
        if (!(await signIn.CheckPasswordSignInAsync(user, current, lockoutOnFailure: true)).Succeeded) return AccountErrors.WrongPassword;
        var result = await store.TrackedAsync(() => users.ChangePasswordAsync(user, current, password));
        if (!result.Succeeded) return result.ToError();
        await MailAsync(user.Id, MailKind.PasswordChanged, cancellationToken);
        return await signIn.CreateUserPrincipalAsync(user);
    }

    public async Task<Result<Success>> ResetPasswordAsync(PlayerId id, string token, string password, CancellationToken cancellationToken)
    {
        if (await users.FindByIdAsync($"{id.Value}") is not { } user) return AccountErrors.LinkExpired;
        var result = await store.TrackedAsync(() => users.ResetPasswordAsync(user, token, password));
        if (!result.Succeeded) return result.ToError();
        // The link came from the mailbox, so the address is right.
        user.EmailConfirmed = true;
        user.LockoutEnd = null;
        user.AccessFailedCount = 0;
        await MailAsync(user.Id, MailKind.PasswordChanged, cancellationToken);
        return Success.Value;
    }

    public async Task<Result<Success>> ConfirmEmailAsync(PlayerId id, string token, CancellationToken cancellationToken)
    {
        if (await users.FindByIdAsync($"{id.Value}") is not { } user) return AccountErrors.LinkExpired;
        var result = await store.TrackedAsync(() => users.ConfirmEmailAsync(user, token));
        return result.Succeeded ? Success.Value : AccountErrors.LinkExpired;
    }

    public async Task MailPasswordResetAsync(string email, CancellationToken cancellationToken)
    {
        // Postgres refuses a zero character, and no account can have one.
        if (!email.Contains('\0') && await users.FindByEmailAsync(email) is { } user) await MailAsync(user.Id, MailKind.ResetPassword, cancellationToken);
    }

    public async Task MailConfirmationAsync(PlayerId id, CancellationToken cancellationToken)
    {
        if (await users.FindByIdAsync($"{id.Value}") is { EmailConfirmed: false } user) await MailAsync(user.Id, MailKind.ConfirmEmail, cancellationToken);
    }

    /// <summary>The job sends it after the save.</summary>
    private async Task MailAsync(Guid user, MailKind kind, CancellationToken cancellationToken)
    {
        if (!mail.Value.IsOn) return;
        var now = clock.GetUtcNow();
        var recent = now - Quiet;
        if (kind != MailKind.PasswordChanged && await db.Set<AccountMail>().AnyAsync(one => one.UserId == user && one.Kind == kind && one.AskedAt > recent, cancellationToken)) return;
        db.Add(new AccountMail { UserId = user, Kind = kind, AskedAt = now, NextAttemptAt = now });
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
        return !result.Succeeded ? AccountErrors.SignInFailed : SuspensionOf(user) is { } suspension ? AccountErrors.Suspended(suspension) : await signIn.CreateUserPrincipalAsync(user);
    }

    public async Task<Result<ClaimsPrincipal>> RenewAsync(ClaimsPrincipal principal, CancellationToken cancellationToken) =>
        await signIn.ValidateSecurityStampAsync(principal) is { } user && SuspensionOf(user) is null ? await signIn.CreateUserPrincipalAsync(user) : AccountErrors.SignInFailed;

    public async Task<Result<Success>> CheckPasswordAsync(PlayerId id, string password, CancellationToken cancellationToken) =>
        await users.FindByIdAsync($"{id.Value}") is not { } user ? AccountErrors.SignInFailed
        : (await signIn.CheckPasswordSignInAsync(user, password, lockoutOnFailure: true)).Succeeded ? Success.Value
        : AccountErrors.PasswordNeeded;

    public async Task DeleteAsync(PlayerId id, CancellationToken cancellationToken)
    {
        if (await users.FindByIdAsync($"{id.Value}") is { Role: null } user) await store.TrackedAsync(() => users.DeleteAsync(user));
    }

    public async Task<IReadOnlyDictionary<PlayerId, PlayerAccount>> ListAsync(PlayerId[] players, CancellationToken cancellationToken)
    {
        var ids = Array.ConvertAll(players, player => player.Value);
        return await db.Users.AsNoTracking().Where(user => user.Role == null && ids.Contains(user.Id)).ToDictionaryAsync(
            user => new PlayerId(user.Id),
            user => new PlayerAccount(user.Email!, user.SuspendedUntil is { } until ? new Suspension(until, user.SuspensionReason!) : null), cancellationToken);
    }

    public async Task<PlayerId?> FindByEmailAsync(string email, CancellationToken cancellationToken) =>
        await users.FindByEmailAsync(email) is { Role: null } user ? new PlayerId(user.Id) : null;

    public async Task SuspendAsync(PlayerId id, Suspension? suspension, CancellationToken cancellationToken)
    {
        if (await users.FindByIdAsync($"{id.Value}") is not { Role: null } user) return;
        (user.SuspendedUntil, user.SuspensionReason) = (suspension?.Until, suspension?.Reason);
        await store.TrackedAsync(() => users.UpdateSecurityStampAsync(user));
    }

    /// <summary>Null: there is none, or it is over.</summary>
    private Suspension? SuspensionOf(AppUser user) => user.SuspendedUntil is { } until && until > clock.GetUtcNow() ? new Suspension(until, user.SuspensionReason!) : null;
}
