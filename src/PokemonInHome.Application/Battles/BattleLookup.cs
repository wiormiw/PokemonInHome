using Microsoft.EntityFrameworkCore;
using PokemonInHome.Domain.Battles;
using PokemonInHome.Domain.Players;

namespace PokemonInHome.Application.Battles;

internal static class BattleLookup
{
    /// <summary>Finds a battle of this player. The battles of other players do not exist for them.</summary>
    public static Task<Battle?> FindBattleAsync(this DbContext db, BattleId id, PlayerId player, CancellationToken cancellationToken) =>
        db.Set<Battle>().Include(battle => battle.Fighters).SingleOrDefaultAsync(
            battle => battle.Id == id && (battle.ChallengerId == player || battle.OpponentId == player), cancellationToken);
}
