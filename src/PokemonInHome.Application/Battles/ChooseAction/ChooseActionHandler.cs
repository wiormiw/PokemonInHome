using Microsoft.EntityFrameworkCore;
using PokemonInHome.Application.Abstractions.Identity;
using PokemonInHome.Application.Abstractions.Messaging;
using PokemonInHome.Application.Abstractions.Persistence;
using PokemonInHome.Domain.Battles;
using PokemonInHome.Domain.Results;

namespace PokemonInHome.Application.Battles.ChooseAction;

internal sealed class ChooseActionHandler(DbContext db, ICurrentUser user, IRowLocks locks, Random random, TimeProvider clock)
    : ICommandHandler<ChooseActionCommand, Success>
{
    public async Task<Result<Success>> Handle(ChooseActionCommand command, CancellationToken cancellationToken)
    {
        var id = new BattleId(command.BattleId);
        // Both players often choose at the same moment. With only the row version, one of them would get a 409.
        await locks.BattleAsync(id, cancellationToken);
        return await db.FindBattleAsync(id, user.Id, cancellationToken) is { } battle
            ? battle.Choose(user.Id, command.Turn, command.Action, random, clock.GetUtcNow())
            : BattleErrors.NotFound(id);
    }
}
