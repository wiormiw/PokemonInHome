using System.ComponentModel.DataAnnotations;

namespace PokemonInHome.Infrastructure.Mail;

/// <summary>The mail server (SMTP). Bound from "Mail".</summary>
internal sealed class MailOptions
{
    public const string Section = "Mail";

    /// <summary>Empty: the game sends no emails.</summary>
    public string? Host { get; init; }

    [Range(1, 65535)]
    public int Port { get; init; } = 587;

    /// <summary>Only a mail server on this machine may work without it.</summary>
    public bool Tls { get; init; } = true;

    public string? UserName { get; init; }

    public string? Password { get; init; }

    /// <summary>The address of the sender. Gmail takes only the address of the account.</summary>
    public string? From { get; init; }

    /// <summary>The address of the game, for the links. It is a setting, because a visitor can choose the host name of a request.</summary>
    public string? GameUrl { get; init; }

    public bool IsOn => !string.IsNullOrEmpty(Host);

    public bool IsComplete => !IsOn || (!string.IsNullOrEmpty(From) && Uri.TryCreate(GameUrl, UriKind.Absolute, out _));
}
