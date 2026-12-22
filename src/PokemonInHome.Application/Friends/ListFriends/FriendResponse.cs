using PokemonInHome.Domain.Players;

namespace PokemonInHome.Application.Friends.ListFriends;

/// <summary>IsOnline is always false for somebody who is not a friend yet.</summary>
public sealed record FriendResponse(string TrainerName, int TrainerId, FriendState State, bool IsOnline, TrainerLook? Look);
