using Microsoft.EntityFrameworkCore;
using PokemonInHome.Application.Abstractions.Identity;
using PokemonInHome.Application.Abstractions.Messaging;
using PokemonInHome.Application.Accounts;
using PokemonInHome.Application.Friends;
using PokemonInHome.Domain.Chats;
using PokemonInHome.Domain.Players;
using PokemonInHome.Domain.Results;

namespace PokemonInHome.Application.Chats.InviteToGroup;

internal sealed class InviteToGroupHandler(DbContext db, ICurrentUser user) : ICommandHandler<InviteToGroupCommand, Success>
{
    public async Task<Result<Success>> Handle(InviteToGroupCommand command, CancellationToken cancellationToken)
    {
        if (await db.FindAsync<ChatGroup>([new ChatGroupId(command.GroupId)], cancellationToken) is not { } group) return ChatErrors.GroupNotFound;
        if (await db.FindPlayerAsync(command.TrainerName, cancellationToken) is not { } friend) return PlayerErrors.NotFound(command.TrainerName);
        return await db.AreFriendsAsync(user.Id, friend.Id, cancellationToken) ? group.Invite(user.Id, friend.Id) : FriendErrors.Needed;
    }
}
