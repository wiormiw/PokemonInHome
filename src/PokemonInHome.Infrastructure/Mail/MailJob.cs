using System.Net;
using System.Net.Mail;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using PokemonInHome.Infrastructure.Identity;
using PokemonInHome.Infrastructure.Jobs;
using PokemonInHome.Infrastructure.Persistence;

namespace PokemonInHome.Infrastructure.Mail;

/// <summary>
/// Sends the emails, one at a time, at least once. It is not an outbox handler: a slow mail server would hold up the live messages of the game.
/// A round takes an email by moving its next attempt into the future, so no transaction is open while the mail server thinks, and a crash only means a later try.
/// </summary>
internal sealed partial class MailJob(IServiceScopeFactory scopes, IOptions<MailOptions> options, TimeProvider clock, ILogger<MailJob> logger) : Job(clock, logger)
{
    private static readonly TimeSpan Patience = TimeSpan.FromSeconds(20);

    protected override async Task<TimeSpan?> RunAsync(CancellationToken cancellationToken)
    {
        var settings = options.Value;
        if (!settings.IsOn)
        {
            Off(Logger);
            return null;
        }

        await using var scope = scopes.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var now = Clock.GetUtcNow();
        // The pause doubles from one minute to about one hour. After a day the email is gone, because nobody waits for it anymore.
        var taken = await db.Set<AccountMail>().FromSql($"""
            UPDATE account_mails SET attempts = attempts + 1, next_attempt_at = {now} + interval '1 minute' * (1 << least(attempts, 6))
            WHERE id = (SELECT id FROM account_mails WHERE next_attempt_at <= {now} ORDER BY next_attempt_at LIMIT 1 FOR UPDATE SKIP LOCKED)
            RETURNING *
            """).AsNoTracking().ToListAsync(cancellationToken);
        if (taken is not [var mail])
        {
            var old = now.AddDays(-1);
            await db.Set<AccountMail>().Where(one => one.AskedAt < old).ExecuteDeleteAsync(cancellationToken);
            return TimeSpan.FromSeconds(1);
        }

        var users = scope.ServiceProvider.GetRequiredService<UserManager<AppUser>>();
        if (await users.FindByIdAsync($"{mail.UserId}") is { } user) await SendAsync(settings, user.Email!, await WriteAsync(users, user, mail.Kind, settings), cancellationToken);
        await db.Set<AccountMail>().Where(one => one.Id == mail.Id).ExecuteUpdateAsync(set => set.SetProperty(one => one.NextAttemptAt, (DateTimeOffset?)null), cancellationToken);
        return TimeSpan.Zero;
    }

    private static async Task<(string Subject, string Text)> WriteAsync(UserManager<AppUser> users, AppUser user, MailKind kind, MailOptions settings)
    {
        return kind switch
        {
            MailKind.ConfirmEmail => ("Confirm your email",
                $"Welcome to Pokémon In Home!\n\nOpen this link to confirm that this address is yours:\n{Link("confirm", await users.GenerateEmailConfirmationTokenAsync(user))}\n\nIt works for 2 hours. If you did not make an account, you can ignore this email."),
            MailKind.ResetPassword => ("Choose a new password",
                $"Somebody asked for a new password for your account in Pokémon In Home.\n\nOpen this link to choose one:\n{Link("reset", await users.GeneratePasswordResetTokenAsync(user))}\n\nIt works for 2 hours, and one time. If that was not you, ignore this email. Your password stays as it is."),
            MailKind.PasswordChanged => ("Your password changed",
                $"The password of your account in Pokémon In Home is new, and all other devices are signed out.\n\nIf that was not you, choose a new one now: open {settings.GameUrl!.TrimEnd('/')} and take \"I forgot my password\"."),
            _ => throw new InvalidOperationException($"There is no text for {kind}."),
        };

        // After the #, so the token is never in the log of a server or a proxy.
        string Link(string what, string token) => $"{settings.GameUrl!.TrimEnd('/')}/account#do={what}&id={user.Id}&token={Uri.EscapeDataString(token)}";
    }

    private static async Task SendAsync(MailOptions settings, string to, (string Subject, string Text) letter, CancellationToken cancellationToken)
    {
        using var client = new SmtpClient(settings.Host, settings.Port) { EnableSsl = settings.Tls };
        if (!string.IsNullOrEmpty(settings.UserName)) client.Credentials = new NetworkCredential(settings.UserName, settings.Password);
        using var message = new MailMessage(new MailAddress(settings.From!, "Pokémon In Home"), new MailAddress(to)) { Subject = letter.Subject, Body = letter.Text };
        // Its own Timeout does not work for the async call.
        using var patience = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        patience.CancelAfter(Patience);
        await client.SendMailAsync(message, patience.Token);
    }

    [LoggerMessage(EventId = 530, Level = LogLevel.Warning, Message = "Mail:Host is empty, so nobody can confirm an email or replace a forgotten password")]
    private static partial void Off(ILogger logger);
}
