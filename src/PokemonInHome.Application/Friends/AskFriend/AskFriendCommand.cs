using PokemonInHome.Application.Abstractions.Messaging;
using PokemonInHome.Domain.Results;

namespace PokemonInHome.Application.Friends.AskFriend;

public sealed record AskFriendCommand(string TrainerName) : ICommand<Success>;
