using Microsoft.EntityFrameworkCore;
using PokemonInHome.Application.Abstractions.Identity;
using PokemonInHome.Application.Abstractions.Messaging;
using PokemonInHome.Domain.Chats;
using PokemonInHome.Domain.Results;

namespace PokemonInHome.Application.Chats.JoinGroup;

internal sealed class JoinGroupHandler(DbContext db, ICurrentUser user) : ICommandHandler<JoinGroupCommand, Success>
{
    public async Task<Result<Success>> Handle(JoinGroupCommand command, CancellationToken cancellationToken)
    {
        if (await db.HasMaxGroupsAsync(user.Id, cancellationToken)) return ChatErrors.TooManyGroups;
        return await db.FindAsync<ChatGroup>([new ChatGroupId(command.GroupId)], cancellationToken) is { } group ? group.Join(user.Id) : ChatErrors.GroupNotFound;
    }
}
