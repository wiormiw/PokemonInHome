using Microsoft.EntityFrameworkCore;
using PokemonInHome.Application.Abstractions.Identity;
using PokemonInHome.Application.Abstractions.Messaging;
using PokemonInHome.Application.Abstractions.Persistence;
using PokemonInHome.Domain.Battles;
using PokemonInHome.Domain.Pokemon;
using PokemonInHome.Domain.Results;

namespace PokemonInHome.Application.Battles.AcceptBattle;

internal sealed class AcceptBattleHandler(DbContext db, ICurrentUser user, IRowLocks locks, TimeProvider clock) : ICommandHandler<AcceptBattleCommand, Success>
{
    public async Task<Result<Success>> Handle(AcceptBattleCommand command, CancellationToken cancellationToken)
    {
        var id = new BattleId(command.BattleId);
        if (await db.FindBattleAsync(id, user.Id, cancellationToken) is not { } battle) return BattleErrors.NotFound(id);

        // Each player fights one battle. The lock makes two accepted challenges of one player go one after the other.
        await locks.PlayersAsync([battle.ChallengerId, battle.OpponentId], cancellationToken);
        if (await db.Set<Battle>().AnyAsync(one => one.State == BattleState.Active
                && (one.ChallengerId == battle.ChallengerId || one.OpponentId == battle.ChallengerId
                    || one.ChallengerId == battle.OpponentId || one.OpponentId == battle.OpponentId), cancellationToken))
            return BattleErrors.AlreadyFighting;

        // From here to the commit no Pokémon of the two teams can move, and after it the running battle keeps them.
        var challengers = battle.Fighters.Where(one => one.IsChallenger).Select(one => one.PokemonId).ToArray();
        await locks.KeepOwnersAsync([.. challengers, .. command.PokemonIds.Take(BattleRules.MaxTeam).Select(one => new OwnedPokemonId(one))], cancellationToken);
        if (await db.Set<OwnedPokemon>().CountAsync(one => challengers.Contains(one.Id) && one.OwnerId == battle.ChallengerId, cancellationToken) != challengers.Length)
            return BattleErrors.TeamChanged;

        var team = await db.LoadTeamAsync(user.Id, command.PokemonIds, cancellationToken);
        return team is Error error ? error : battle.Accept(user.Id, (IReadOnlyList<Fighter>)team.Value!, clock.GetUtcNow());
    }
}
