namespace PokemonInHome.Infrastructure.Mail;

/// <summary>An email that waits, or was sent in the last day. It holds no token and no text: both are made when it goes out, so nobody finds a way into an account here.</summary>
internal sealed class AccountMail
{
    public Guid Id { get; init; } = Guid.CreateVersion7();

    public required Guid UserId { get; init; }

    public required MailKind Kind { get; init; }

    public required DateTimeOffset AskedAt { get; init; }

    /// <summary>Null: it is sent.</summary>
    public required DateTimeOffset? NextAttemptAt { get; init; }

    public int Attempts { get; init; }
}
