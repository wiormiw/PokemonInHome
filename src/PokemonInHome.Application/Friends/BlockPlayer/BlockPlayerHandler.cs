using Microsoft.EntityFrameworkCore;
using PokemonInHome.Application.Abstractions.Identity;
using PokemonInHome.Application.Abstractions.Messaging;
using PokemonInHome.Application.Accounts;
using PokemonInHome.Domain.Players;
using PokemonInHome.Domain.Results;

namespace PokemonInHome.Application.Friends.BlockPlayer;

/// <summary>Ends the friendship or the question too. The other trainer sees only that the friendship is over.</summary>
internal sealed class BlockPlayerHandler(DbContext db, ICurrentUser user) : ICommandHandler<BlockPlayerCommand, Success>
{
    public async Task<Result<Success>> Handle(BlockPlayerCommand command, CancellationToken cancellationToken)
    {
        if (await db.FindPlayerAsync(command.TrainerName, cancellationToken) is not { } other) return PlayerErrors.NotFound(command.TrainerName);
        if (other.Id == user.Id) return ValidationError.For("trainerName", "You cannot block yourself.");
        if (await db.FindFriendshipAsync(user.Id, other.Id, cancellationToken) is { } friendship)
        {
            friendship.End();
            db.Remove(friendship);
        }
        if (!await db.BlocksOf(user.Id).AnyAsync(block => block.BlockedId == other.Id, cancellationToken)) db.Add(new PlayerBlock(user.Id, other.Id));
        return Success.Value;
    }
}
