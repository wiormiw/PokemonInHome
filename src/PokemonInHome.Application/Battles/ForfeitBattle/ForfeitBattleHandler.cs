using Microsoft.EntityFrameworkCore;
using PokemonInHome.Application.Abstractions.Identity;
using PokemonInHome.Application.Abstractions.Messaging;
using PokemonInHome.Domain.Battles;
using PokemonInHome.Domain.Results;

namespace PokemonInHome.Application.Battles.ForfeitBattle;

internal sealed class ForfeitBattleHandler(DbContext db, ICurrentUser user) : ICommandHandler<ForfeitBattleCommand, Success>
{
    public async Task<Result<Success>> Handle(ForfeitBattleCommand command, CancellationToken cancellationToken)
    {
        var id = new BattleId(command.BattleId);
        return await db.FindBattleAsync(id, user.Id, cancellationToken) is { } battle ? battle.Forfeit(user.Id) : BattleErrors.NotFound(id);
    }
}
