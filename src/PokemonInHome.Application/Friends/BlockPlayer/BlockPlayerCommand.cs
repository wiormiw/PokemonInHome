using PokemonInHome.Application.Abstractions.Messaging;
using PokemonInHome.Domain.Results;

namespace PokemonInHome.Application.Friends.BlockPlayer;

public sealed record BlockPlayerCommand(string TrainerName) : ICommand<Success>;
