using Microsoft.EntityFrameworkCore;
using PokemonInHome.Application.Abstractions.Identity;
using PokemonInHome.Application.Abstractions.Messaging;
using PokemonInHome.Application.Accounts;
using PokemonInHome.Domain.Chats;
using PokemonInHome.Domain.Players;
using PokemonInHome.Domain.Results;

namespace PokemonInHome.Application.Chats.RemoveFromGroup;

internal sealed class RemoveFromGroupHandler(DbContext db, ICurrentUser user) : ICommandHandler<RemoveFromGroupCommand, Success>
{
    public async Task<Result<Success>> Handle(RemoveFromGroupCommand command, CancellationToken cancellationToken)
    {
        if (await db.FindAsync<ChatGroup>([new ChatGroupId(command.GroupId)], cancellationToken) is not { } group) return ChatErrors.GroupNotFound;
        if (await db.FindPlayerAsync(command.TrainerName, cancellationToken) is not { } player) return PlayerErrors.NotFound(command.TrainerName);
        var removed = group.Remove(user.Id, player.Id);
        // Nobody is left, so the group and its messages go too. A reported message stays: nobody can delete it by leaving.
        if (removed is Success && group.Members is [] && !await HasReportsAsync(group.Id, cancellationToken)) db.Remove(group);
        return removed;
    }

    private Task<bool> HasReportsAsync(ChatGroupId group, CancellationToken cancellationToken) => db.Set<MessageReport>()
        .AnyAsync(report => db.Set<ChatMessage>().Any(message => message.Id == report.MessageId && message.GroupId == group), cancellationToken);
}
