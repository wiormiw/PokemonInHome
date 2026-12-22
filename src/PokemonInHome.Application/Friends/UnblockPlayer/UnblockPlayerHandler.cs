using Microsoft.EntityFrameworkCore;
using PokemonInHome.Application.Abstractions.Identity;
using PokemonInHome.Application.Abstractions.Messaging;
using PokemonInHome.Application.Accounts;
using PokemonInHome.Domain.Players;
using PokemonInHome.Domain.Results;

namespace PokemonInHome.Application.Friends.UnblockPlayer;

internal sealed class UnblockPlayerHandler(DbContext db, ICurrentUser user) : ICommandHandler<UnblockPlayerCommand, Success>
{
    public async Task<Result<Success>> Handle(UnblockPlayerCommand command, CancellationToken cancellationToken)
    {
        if (await db.FindPlayerAsync(command.TrainerName, cancellationToken) is not { } other
            || await db.BlocksOf(user.Id).SingleOrDefaultAsync(block => block.BlockedId == other.Id, cancellationToken) is not { } block)
            return PlayerErrors.NotFound(command.TrainerName);
        db.Remove(block);
        return Success.Value;
    }
}
