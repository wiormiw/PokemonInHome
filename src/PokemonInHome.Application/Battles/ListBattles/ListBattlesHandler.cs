using Microsoft.EntityFrameworkCore;
using PokemonInHome.Application.Abstractions.Identity;
using PokemonInHome.Application.Abstractions.Messaging;
using PokemonInHome.Domain.Battles;
using PokemonInHome.Domain.Players;
using PokemonInHome.Domain.Pokemon;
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
        var finished = mine.Where(battle => battle.State == BattleState.Finished);
        // shortcut: it counts the battles of the player each time, keep the numbers on the player when somebody has many thousands
        var results = await finished
            .GroupBy(battle => battle.WinnerId == null ? (bool?)null : battle.WinnerId == user.Id)
            .Select(group => new { IsWon = group.Key, Count = group.Count() })
            .ToListAsync(cancellationToken);
        return new BattlesResponse(
            CountOf(true), CountOf(false), CountOf(null),
            await ReadOpenAsync(mine.Where(battle => battle.State == BattleState.Pending || battle.State == BattleState.Active), cancellationToken),
            await ReadFinishedAsync(finished, cancellationToken),
            await db.LastTeamOf(user.Id).OrderBy(one => one.Slot)
                .Where(one => db.Set<OwnedPokemon>().Any(pokemon => pokemon.Id == one.PokemonId && pokemon.OwnerId == user.Id))
                .Select(one => one.PokemonId.Value).ToListAsync(cancellationToken));

        int CountOf(bool? isWon) => results.SingleOrDefault(one => one.IsWon == isWon)?.Count ?? 0;
    }

    private Task<List<BattleSummaryResponse>> ReadOpenAsync(IQueryable<Battle> battles, CancellationToken cancellationToken) => (
        from battle in battles.OrderByDescending(one => one.CreatedAt).Take(MaxOpen)
        join challenger in db.Set<Player>() on battle.ChallengerId equals challenger.Id
        join opponent in db.Set<Player>() on battle.OpponentId equals opponent.Id
        orderby battle.CreatedAt descending
        select new BattleSummaryResponse(battle.Id.Value, battle.State, challenger.Name.Value, opponent.Name.Value, battle.CreatedAt)).ToListAsync(cancellationToken);

    private Task<List<FinishedBattleResponse>> ReadFinishedAsync(IQueryable<Battle> battles, CancellationToken cancellationToken) => (
        from battle in battles.OrderByDescending(one => one.CreatedAt).Take(MaxFinished)
        join challenger in db.Set<Player>() on battle.ChallengerId equals challenger.Id
        join opponent in db.Set<Player>() on battle.OpponentId equals opponent.Id
        orderby battle.CreatedAt descending
        select new FinishedBattleResponse(
            battle.Id.Value, challenger.Name.Value, opponent.Name.Value,
            battle.WinnerId == null ? null : battle.WinnerId == battle.ChallengerId ? challenger.Name.Value : opponent.Name.Value,
            battle.CreatedAt,
            battle.Fighters.Where(one => one.IsChallenger).OrderBy(one => one.Slot).Select(one => new TeamMemberResponse(one.SpeciesId.Value, one.IsShiny, one.Hp == 0)).ToList(),
            battle.Fighters.Where(one => !one.IsChallenger).OrderBy(one => one.Slot).Select(one => new TeamMemberResponse(one.SpeciesId.Value, one.IsShiny, one.Hp == 0)).ToList()))
        .ToListAsync(cancellationToken);
}
