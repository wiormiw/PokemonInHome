using Microsoft.EntityFrameworkCore;
using PokemonInHome.Application.Abstractions.Identity;
using PokemonInHome.Application.Abstractions.Messaging;
using PokemonInHome.Application.Accounts;
using PokemonInHome.Domain.Players;
using PokemonInHome.Domain.Results;

namespace PokemonInHome.Application.Friends.RemoveFriend;

/// <summary>Ends a friendship, says no to a question, or takes my question back.</summary>
internal sealed class RemoveFriendHandler(DbContext db, ICurrentUser user) : ICommandHandler<RemoveFriendCommand, Success>
{
    public async Task<Result<Success>> Handle(RemoveFriendCommand command, CancellationToken cancellationToken)
    {
        if (await db.FindPlayerAsync(command.TrainerName, cancellationToken) is not { } other
            || await db.FindFriendshipAsync(user.Id, other.Id, cancellationToken) is not { } friendship)
            return FriendErrors.NotFound(command.TrainerName);
        friendship.End();
        db.Remove(friendship);
        return Success.Value;
    }
}
