using PokemonInHome.Application.Abstractions.Messaging;
using PokemonInHome.Domain.Results;

namespace PokemonInHome.Application.Friends.AskFriend;

/// <param name="Trainer">A name, or the number in the passport.</param>
public sealed record AskFriendCommand(string Trainer) : ICommand<Success>;
