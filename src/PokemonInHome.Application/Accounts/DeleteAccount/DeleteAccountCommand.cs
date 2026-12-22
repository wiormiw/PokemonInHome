using PokemonInHome.Application.Abstractions.Messaging;
using PokemonInHome.Domain.Results;

namespace PokemonInHome.Application.Accounts.DeleteAccount;

/// <summary>The player deletes their own account. Nobody can take it back. Never log this record.</summary>
public sealed record DeleteAccountCommand(string Password) : ICommand<Success>;
