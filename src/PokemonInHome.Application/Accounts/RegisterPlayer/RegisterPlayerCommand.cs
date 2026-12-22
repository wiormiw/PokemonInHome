using PokemonInHome.Application.Abstractions.Messaging;
using PokemonInHome.Application.Common;
using PokemonInHome.Domain.Species;

namespace PokemonInHome.Application.Accounts.RegisterPlayer;

/// <summary>Makes an account and its player. Never log this record: it has the password.</summary>
public sealed record RegisterPlayerCommand(string Email, string Password, string TrainerName, Region Hometown) : ICommand<IdResponse>;
