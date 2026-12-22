using PokemonInHome.Application.Abstractions.Messaging;
using PokemonInHome.Domain.Results;

namespace PokemonInHome.Application.Accounts.AskPasswordReset;

/// <summary>Sends a link for a new password, when the address has an account.</summary>
public sealed record AskPasswordResetCommand(string Email) : ICommand<Success>;
