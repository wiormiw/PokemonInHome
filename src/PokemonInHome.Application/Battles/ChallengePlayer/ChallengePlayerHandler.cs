using Microsoft.EntityFrameworkCore;
using PokemonInHome.Application.Abstractions.Identity;
using PokemonInHome.Application.Abstractions.Messaging;
using PokemonInHome.Application.Accounts;
using PokemonInHome.Application.Common;
using PokemonInHome.Application.Friends;
using PokemonInHome.Domain.Battles;
using PokemonInHome.Domain.Players;
using PokemonInHome.Domain.Pokemon;
using PokemonInHome.Domain.Results;

namespace PokemonInHome.Application.Battles.ChallengePlayer;

internal sealed class ChallengePlayerHandler(DbContext db, ICurrentUser user, TimeProvider clock) : ICommandHandler<ChallengePlayerCommand, IdResponse>
{
    public async Task<Result<IdResponse>> Handle(ChallengePlayerCommand command, CancellationToken cancellationToken)
    {
        if (await db.FindPlayerAsync(command.Opponent, cancellationToken) is not { } opponent) return PlayerErrors.NotFound(command.Opponent);
        if (!await db.AreFriendsAsync(user.Id, opponent.Id, cancellationToken)) return FriendErrors.Needed;
        if (opponent.Id != user.Id && !await db.LiveConnections(clock.GetUtcNow()).AnyAsync(connection => connection.PlayerId == opponent.Id, cancellationToken))
            return BattleErrors.OpponentOffline;
        // A unique index guards this too, for two requests at the same time.
        if (await db.Set<Battle>().AnyAsync(battle => battle.ChallengerId == user.Id && battle.State == BattleState.Pending, cancellationToken))
            return BattleErrors.AlreadyChallenged;

        var team = await db.LoadTeamAsync(user.Id, command.PokemonIds, cancellationToken);
        if (team is Error error) return error;
        var created = Battle.Challenge(user.Id, opponent.Id, (IReadOnlyList<Fighter>)team.Value!, clock.GetUtcNow());
        if (created is Error refused) return refused;

        var battle = (Battle)created.Value!;
        if (!await db.Set<OwnedPokemon>().AnyAsync(pokemon => pokemon.OwnerId == opponent.Id, cancellationToken)
            && battle.DeclineWithoutTeam() is Error late) return late;
        db.Add(battle);
        return new IdResponse(battle.Id.Value);
    }
}
