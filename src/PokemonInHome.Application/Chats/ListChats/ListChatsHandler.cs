using Microsoft.EntityFrameworkCore;
using PokemonInHome.Application.Abstractions.Identity;
using PokemonInHome.Application.Abstractions.Messaging;
using PokemonInHome.Application.Friends;
using PokemonInHome.Domain.Chats;
using PokemonInHome.Domain.Players;
using PokemonInHome.Domain.Results;

namespace PokemonInHome.Application.Chats.ListChats;

internal sealed class ListChatsHandler(DbContext db, ICurrentUser user, TimeProvider clock) : IQueryHandler<ListChatsQuery, ChatsResponse>
{
    public async Task<Result<ChatsResponse>> Handle(ListChatsQuery query, CancellationToken cancellationToken)
    {
        var oldest = clock.GetUtcNow() - ChatMessage.Age;
        var fresh = db.Set<ChatMessage>().Where(message => message.CreatedAt > oldest);
        var friends = await (
            from friendship in db.Set<Friendship>()
            where friendship.AcceptedAt != null && (friendship.FirstId == user.Id || friendship.SecondId == user.Id)
            join friend in db.Set<Player>() on friendship.FirstId == user.Id ? friendship.SecondId : friendship.FirstId equals friend.Id
            from last in fresh
                .Where(message => (message.SenderId == user.Id && message.RecipientId == friend.Id) || (message.SenderId == friend.Id && message.RecipientId == user.Id))
                .OrderByDescending(message => message.Id).Take(1)
            select new { friend.Name, last.Id, last.CreatedAt, IsMine = last.SenderId == user.Id }).ToListAsync(cancellationToken);

        var blocked = db.BlocksOf(user.Id);
        var groups = await db.Set<ChatGroup>().AsNoTracking()
            .Where(group => group.Members.Contains(user.Id) || group.Invited.Contains(user.Id))
            .Select(group => new
            {
                Group = group,
                Last = fresh.Where(message => message.GroupId == group.Id && !blocked.Any(block => block.BlockedId == message.SenderId))
                    .OrderByDescending(message => message.Id).Select(message => new { message.Id, message.CreatedAt, IsMine = message.SenderId == user.Id }).FirstOrDefault(),
            })
            .ToListAsync(cancellationToken);
        var ids = groups.SelectMany(one => one.Group.Members.Concat(one.Group.Invited)).Distinct().ToArray();
        var names = await db.Set<Player>().Where(player => ids.Contains(player.Id)).ToDictionaryAsync(player => player.Id, player => player.Name.Value, cancellationToken);

        return new ChatsResponse(
            [.. friends.OrderByDescending(one => one.CreatedAt).Select(one => new FriendChatResponse(one.Name.Value, one.Id.Value, one.CreatedAt, one.IsMine))],
            [.. groups.OrderByDescending(one => one.Last?.CreatedAt ?? one.Group.CreatedAt).Select(one =>
            {
                var isInvite = !one.Group.Members.Contains(user.Id);
                return new GroupResponse(
                    one.Group.Id.Value, one.Group.Name, isInvite, [.. one.Group.Members.Select(id => names[id])], [.. one.Group.Invited.Select(id => names[id])],
                    isInvite ? null : one.Last?.Id.Value, isInvite ? null : one.Last?.CreatedAt, !isInvite && one.Last is { IsMine: true });
            })]);
    }
}
