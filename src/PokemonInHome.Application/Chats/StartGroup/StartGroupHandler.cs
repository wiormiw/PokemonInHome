using Microsoft.EntityFrameworkCore;
using PokemonInHome.Application.Abstractions.Identity;
using PokemonInHome.Application.Abstractions.Messaging;
using PokemonInHome.Application.Common;
using PokemonInHome.Domain.Chats;
using PokemonInHome.Domain.Results;

namespace PokemonInHome.Application.Chats.StartGroup;

internal sealed class StartGroupHandler(DbContext db, ICurrentUser user) : ICommandHandler<StartGroupCommand, IdResponse>
{
    public async Task<Result<IdResponse>> Handle(StartGroupCommand command, CancellationToken cancellationToken)
    {
        if (await db.HasMaxGroupsAsync(user.Id, cancellationToken)) return ChatErrors.TooManyGroups;
        var started = ChatGroup.Start(user.Id, command.Name);
        if (started is Error error) return error;
        var group = (ChatGroup)started.Value!;
        db.Add(group);
        return new IdResponse(group.Id.Value);
    }
}
