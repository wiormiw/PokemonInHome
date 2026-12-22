using PokemonInHome.Application.Abstractions.Messaging;
using PokemonInHome.Application.Common;

namespace PokemonInHome.Application.Accounts.RegisterPlayer;

/// <summary>Makes an account and its player. Never log this record: it has the password.</summary>
public sealed record RegisterPlayerCommand(string Email, string Password, string TrainerName) : ICommand<IdResponse>;
