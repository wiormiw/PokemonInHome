using Microsoft.EntityFrameworkCore;
using PokemonInHome.Application.Abstractions.Identity;
using PokemonInHome.Application.Accounts;
using PokemonInHome.Application.Friends;
using PokemonInHome.Domain.Chats;
using PokemonInHome.Domain.Players;
using PokemonInHome.Domain.Results;

namespace PokemonInHome.Application.Chats;

/// <summary>Finds a chat and checks that the player may be in it. Reading and writing have the same rule.</summary>
internal sealed class ChatDoor(DbContext db, ICurrentUser user)
{
    public async Task<Result<OpenChat>> OpenAsync(ChatTarget target, CancellationToken cancellationToken)
    {
        if (target.GroupId is { } id)
        {
            var group = await db.FindAsync<ChatGroup>([new ChatGroupId(id)], cancellationToken);
            return group?.Members.Contains(user.Id) == true ? new OpenChat(null, group) : ChatErrors.GroupNotFound;
        }
        if (await db.FindPlayerAsync(target.TrainerName!, cancellationToken) is not { } friend) return PlayerErrors.NotFound(target.TrainerName!);
        return friend.Id != user.Id && await db.AreFriendsAsync(user.Id, friend.Id, cancellationToken) ? new OpenChat(friend.Id, null) : FriendErrors.Needed;
    }
}
