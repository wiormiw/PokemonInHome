using PokemonInHome.Application.Abstractions.Messaging;
using PokemonInHome.Domain.Results;

namespace PokemonInHome.Application.Friends.UnblockPlayer;

public sealed record UnblockPlayerCommand(string TrainerName) : ICommand<Success>;
