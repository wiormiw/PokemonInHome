using PokemonInHome.Application.Abstractions.Messaging;
using PokemonInHome.Domain.Results;

namespace PokemonInHome.Application.Accounts.AskEmailConfirmation;

/// <summary>Sends the link that confirms the address one more time.</summary>
public sealed record AskEmailConfirmationCommand() : ICommand<Success>;
