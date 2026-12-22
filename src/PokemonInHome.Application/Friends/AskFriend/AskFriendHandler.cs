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
        if (await FindAsync(command.Trainer, cancellationToken) is not { } other) return PlayerErrors.NotFound(command.Trainer);
        if (await db.BlocksOf(user.Id).AnyAsync(block => block.BlockedId == other.Id, cancellationToken)) return FriendErrors.Blocked;
        // The same answer as for nobody, so a blocked trainer does not learn it.
        if (await db.BlocksOf(other.Id).AnyAsync(block => block.BlockedId == user.Id, cancellationToken)) return PlayerErrors.NotFound(command.Trainer);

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

    /// <summary>The number goes first: a name can look like the number of somebody else.</summary>
    private async Task<Player?> FindAsync(string trainer, CancellationToken cancellationToken) =>
        TrainerId.Read(trainer) is { } number && await db.Set<Player>().AsNoTracking().SingleOrDefaultAsync(player => player.TrainerId == number && player.LeftAt == null, cancellationToken) is { } player
            ? player
            : await db.FindPlayerAsync(trainer, cancellationToken);
}
