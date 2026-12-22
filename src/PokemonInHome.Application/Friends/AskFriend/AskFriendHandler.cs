using Microsoft.EntityFrameworkCore;
using PokemonInHome.Application.Abstractions.Identity;
using PokemonInHome.Application.Abstractions.Messaging;
using PokemonInHome.Application.Accounts;
using PokemonInHome.Domain.Players;
using PokemonInHome.Domain.Results;

namespace PokemonInHome.Application.Friends.AskFriend;

/// <summary>A question to somebody who asked me already is a yes.</summary>
internal sealed class AskFriendHandler(DbContext db, ICurrentUser user, TimeProvider clock) : ICommandHandler<AskFriendCommand, Success>
{
    public async Task<Result<Success>> Handle(AskFriendCommand command, CancellationToken cancellationToken)
    {
        if (await db.FindPlayerAsync(command.TrainerName, cancellationToken) is not { } other) return PlayerErrors.NotFound(command.TrainerName);

        // shortcut: parallel requests can pass this limit by a few, add a lock on the player if that ever matters
        if (await db.Set<Friendship>().CountAsync(
            one => (one.FirstId == user.Id || one.SecondId == user.Id) && (one.AcceptedAt != null || one.AskedById == user.Id), cancellationToken) >= Friendship.MaxPerPlayer)
            return FriendErrors.TooMany;

        if (await db.FindFriendshipAsync(user.Id, other.Id, cancellationToken) is { } friendship) return friendship.Accept(user.Id, clock.GetUtcNow());
        switch (Friendship.Ask(user.Id, other.Id))
        {
            case Friendship asked:
                db.Add(asked);
                return Success.Value;
            case Error error:
                return error;
            default:
                throw new InvalidOperationException("A result is a value or an error.");
        }
    }
}
