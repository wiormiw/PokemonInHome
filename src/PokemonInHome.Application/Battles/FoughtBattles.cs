using Microsoft.EntityFrameworkCore;
using PokemonInHome.Domain.Battles;
using PokemonInHome.Domain.Players;

namespace PokemonInHome.Application.Battles;

internal static class FoughtBattles
{
    /// <summary>The Pokémon that this player sent into battles. A challenge that nobody accepted does not count.</summary>
    public static IQueryable<Fighter> FightersOf(this DbContext db, PlayerId player) =>
        from battle in db.Set<Battle>()
        where battle.State == BattleState.Active || battle.State == BattleState.Finished
        where battle.ChallengerId == player || battle.OpponentId == player
        from one in battle.Fighters
        where one.IsChallenger == (battle.ChallengerId == player)
        select one;

    /// <summary>The team of the newest battle.</summary>
    public static IQueryable<Fighter> LastTeamOf(this DbContext db, PlayerId player) =>
        from battle in db.Set<Battle>()
            .Where(battle => battle.State == BattleState.Active || battle.State == BattleState.Finished)
            .Where(battle => battle.ChallengerId == player || battle.OpponentId == player)
            .OrderByDescending(battle => battle.CreatedAt).Take(1)
        from one in battle.Fighters
        where one.IsChallenger == (battle.ChallengerId == player)
        select one;
}
