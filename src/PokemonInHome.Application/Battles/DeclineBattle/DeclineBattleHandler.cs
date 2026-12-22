using Microsoft.EntityFrameworkCore;
using PokemonInHome.Application.Abstractions.Identity;
using PokemonInHome.Application.Abstractions.Messaging;
using PokemonInHome.Domain.Battles;
using PokemonInHome.Domain.Results;

namespace PokemonInHome.Application.Battles.DeclineBattle;

internal sealed class DeclineBattleHandler(DbContext db, ICurrentUser user) : ICommandHandler<DeclineBattleCommand, Success>
{
    public async Task<Result<Success>> Handle(DeclineBattleCommand command, CancellationToken cancellationToken)
    {
        var id = new BattleId(command.BattleId);
        return await db.FindBattleAsync(id, user.Id, cancellationToken) is { } battle ? battle.Decline() : BattleErrors.NotFound(id);
    }
}
