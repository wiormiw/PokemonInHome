using PokemonInHome.Application.Abstractions.Messaging;

namespace PokemonInHome.Application.Friends.ListFriends;

public sealed record ListFriendsQuery : IQuery<FriendResponse[]>;
