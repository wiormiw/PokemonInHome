using PokemonInHome.Application.Abstractions.Messaging;
using PokemonInHome.Domain.Results;

namespace PokemonInHome.Application.Accounts.ConfirmEmail;

/// <summary>The player has the mailbox: the token came from there.</summary>
public sealed record ConfirmEmailCommand(Guid Id, string Token) : ICommand<Success>;
