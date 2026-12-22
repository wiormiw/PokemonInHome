using Microsoft.EntityFrameworkCore;
using PokemonInHome.Application.Abstractions.Identity;
using PokemonInHome.Application.Abstractions.Messaging;
using PokemonInHome.Domain.Players;
using PokemonInHome.Domain.Results;

namespace PokemonInHome.Application.Friends.ListFriends;

internal sealed class ListFriendsHandler(DbContext db, ICurrentUser user, TimeProvider clock) : IQueryHandler<ListFriendsQuery, FriendResponse[]>
{
    // shortcut: a player sees at most 300, and only unanswered questions can pass that. Add paging when somebody is that popular
    private const int Max = 300;

    public async Task<Result<FriendResponse[]>> Handle(ListFriendsQuery query, CancellationToken cancellationToken)
    {
        var live = db.LiveConnections(clock.GetUtcNow());
        return await (
            from friendship in db.Set<Friendship>()
            where friendship.FirstId == user.Id || friendship.SecondId == user.Id
            join other in db.Set<Player>() on friendship.FirstId == user.Id ? friendship.SecondId : friendship.FirstId equals other.Id
            orderby friendship.AcceptedAt == null descending, other.NormalizedName
            select new FriendResponse(
                other.Name.Value, other.TrainerId.Value,
                friendship.AcceptedAt != null ? FriendState.Friend : friendship.AskedById == user.Id ? FriendState.Asked : FriendState.AskedYou,
                friendship.AcceptedAt != null && live.Any(connection => connection.PlayerId == other.Id), other.Look))
            .Take(Max).ToArrayAsync(cancellationToken);
    }
}
