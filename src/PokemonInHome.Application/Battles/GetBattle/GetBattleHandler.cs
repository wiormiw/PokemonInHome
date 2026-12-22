using Microsoft.EntityFrameworkCore;
using PokemonInHome.Application.Abstractions.Identity;
using PokemonInHome.Application.Abstractions.Messaging;
using PokemonInHome.Domain.Battles;
using PokemonInHome.Domain.Players;
using PokemonInHome.Domain.Results;

namespace PokemonInHome.Application.Battles.GetBattle;

internal sealed class GetBattleHandler(DbContext db, ICurrentUser user) : IQueryHandler<GetBattleQuery, BattleResponse>
{
    public async Task<Result<BattleResponse>> Handle(GetBattleQuery query, CancellationToken cancellationToken)
    {
        var id = new BattleId(query.BattleId);
        if (await db.FindBattleAsync(id, user.Id, cancellationToken) is not { } battle) return BattleErrors.NotFound(id);

        PlayerId[] players = [battle.ChallengerId, battle.OpponentId];
        var names = await db.Set<Player>().Where(player => players.Contains(player.Id)).ToDictionaryAsync(player => player.Id, player => player.Name.Value, cancellationToken);
        return new BattleResponse(
            id.Value, battle.State, battle.Turn, battle.Deadline,
            Side(battle.ChallengerId, battle.ChallengerAction), Side(battle.OpponentId, battle.OpponentAction),
            battle.WinnerId is { } winner ? names[winner] : null, battle.LastTurn);

        // Before the start the opponent must not see the team, or they choose the best answer to it.
        BattleSideResponse Side(PlayerId player, BattleAction? action) => new(names[player], action is not null, battle.ActiveSlotOf(player),
            battle.Turn == 0
                ? []
                : [.. battle.TeamOf(player).Select(one => new FighterResponse(
                    one.Slot, one.PokemonId.Value, one.SpeciesId.Value, one.Type1, one.Type2, one.Hp, one.MaxHp, one.IsShiny, one.IsSlowed,
                    player == user.Id ? one.Moves : null, player == user.Id ? one.HealsLeft : null))]);
    }
}
