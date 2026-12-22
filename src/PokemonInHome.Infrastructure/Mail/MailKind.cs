namespace PokemonInHome.Infrastructure.Mail;

/// <summary>The names are in the database: do not rename them.</summary>
internal enum MailKind
{
    ConfirmEmail,
    ResetPassword,
    PasswordChanged,
}
