using PokemonInHome.Application.Abstractions.Messaging;
using PokemonInHome.Domain.Results;

namespace PokemonInHome.Application.Friends.RemoveFriend;

public sealed record RemoveFriendCommand(string TrainerName) : ICommand<Success>;
