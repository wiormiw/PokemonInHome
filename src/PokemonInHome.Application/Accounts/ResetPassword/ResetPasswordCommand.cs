using PokemonInHome.Application.Abstractions.Messaging;
using PokemonInHome.Domain.Results;

namespace PokemonInHome.Application.Accounts.ResetPassword;

/// <summary>A new password for a player who forgot the old one, with the token from the email. Never log this record.</summary>
public sealed record ResetPasswordCommand(Guid Id, string Token, string Password) : ICommand<Success>;
