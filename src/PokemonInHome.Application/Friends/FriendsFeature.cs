using PokemonInHome.Application.Events;
using PokemonInHome.Application.Friends.AskFriend;
using PokemonInHome.Application.Friends.ListFriends;
using PokemonInHome.Application.Friends.OnFriendshipChanged;
using PokemonInHome.Application.Friends.RemoveFriend;
using PokemonInHome.Application.Pipeline;
using PokemonInHome.Domain.Players;
using PokemonInHome.Domain.Results;

namespace PokemonInHome.Application.Friends;

internal static class FriendsFeature
{
    public static void AddServices(IServiceCollection services)
    {
        services.AddScoped<FriendCircle>();
        services.AddCommand<AskFriendCommand, Success, AskFriendHandler>();
        services.AddCommand<RemoveFriendCommand, Success, RemoveFriendHandler>();
        services.AddQuery<ListFriendsQuery, FriendResponse[], ListFriendsHandler>();
        services.AddOutboxHandler<FriendshipChanged, NotifyFriendsHandler>();
    }
}
