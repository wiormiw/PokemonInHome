using Microsoft.EntityFrameworkCore;
using PokemonInHome.Application.Abstractions.Identity;
using PokemonInHome.Application.Abstractions.Messaging;
using PokemonInHome.Domain.Battles;
using PokemonInHome.Domain.Players;
using PokemonInHome.Domain.Results;

namespace PokemonInHome.Application.Battles.ListBattles;

internal sealed class ListBattlesHandler(DbContext db, ICurrentUser user) : IQueryHandler<ListBattlesQuery, BattlesResponse>
{
    // shortcut: a player sees at most 100 open challenges, add paging when somebody has more
    private const int MaxOpen = 100;
    private const int MaxFinished = 20;

    public async Task<Result<BattlesResponse>> Handle(ListBattlesQuery query, CancellationToken cancellationToken)
    {
        var mine = db.Set<Battle>().Where(battle => battle.ChallengerId == user.Id || battle.OpponentId == user.Id);
        return new BattlesResponse(
            await ReadAsync(mine.Where(battle => battle.State == BattleState.Pending || battle.State == BattleState.Active), MaxOpen, cancellationToken),
            await ReadAsync(mine.Where(battle => battle.State == BattleState.Finished), MaxFinished, cancellationToken));
    }

    private Task<List<BattleSummaryResponse>> ReadAsync(IQueryable<Battle> battles, int max, CancellationToken cancellationToken) => (
        from battle in battles.OrderByDescending(one => one.CreatedAt).Take(max)
        join challenger in db.Set<Player>() on battle.ChallengerId equals challenger.Id
        join opponent in db.Set<Player>() on battle.OpponentId equals opponent.Id
        orderby battle.CreatedAt descending
        select new BattleSummaryResponse(
            battle.Id.Value, battle.State, challenger.Name.Value, opponent.Name.Value,
            battle.WinnerId == null ? null : battle.WinnerId == battle.ChallengerId ? challenger.Name.Value : opponent.Name.Value,
            battle.CreatedAt)).ToListAsync(cancellationToken);
}
