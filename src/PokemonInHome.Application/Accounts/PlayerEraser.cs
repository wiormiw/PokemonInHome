using Microsoft.EntityFrameworkCore;
using PokemonInHome.Application.Abstractions.Persistence;
using PokemonInHome.Application.Chats;
using PokemonInHome.Domain.Battles;
using PokemonInHome.Domain.Chats;
using PokemonInHome.Domain.Players;
using PokemonInHome.Domain.Results;
using PokemonInHome.Domain.Staff;
using PokemonInHome.Domain.Trades;

namespace PokemonInHome.Application.Accounts;

/// <summary>
/// Deletes an account and everything personal. The other trainers keep their Pokémon, battles and trades, with a name that says nothing.
/// What others see now ends through the domain, so they get their live messages. The rest goes in bulk.
/// </summary>
internal sealed class PlayerEraser(DbContext db, IRowLocks locks, IPlayerData data, IAccounts accounts, TimeProvider clock)
{
    public async Task<Result<Success>> EraseAsync(PlayerId id, CancellationToken cancellationToken)
    {
        // It also starts the transaction that holds the bulk deletes together with the save.
        await locks.PlayersAsync([id], cancellationToken);
        if (await db.Set<Player>().SingleOrDefaultAsync(one => one.Id == id && one.LeftAt == null, cancellationToken) is not { } player) return StaffErrors.PlayerNotFound;

        foreach (var battle in await db.Set<Battle>().Include(one => one.Fighters)
            .Where(one => (one.ChallengerId == id || one.OpponentId == id) && (one.State == BattleState.Pending || one.State == BattleState.Active)).ToListAsync(cancellationToken))
        {
            if (battle.State == BattleState.Pending) battle.Decline();
            else battle.Forfeit(id);
        }
        foreach (var trade in await db.Set<TradeOffer>().Where(one => (one.ProposerId == id || one.RecipientId == id) && one.State == TradeState.Open).ToListAsync(cancellationToken))
            trade.CancelAsConflicting();
        foreach (var friendship in await db.Set<Friendship>().Where(one => one.FirstId == id || one.SecondId == id).ToListAsync(cancellationToken))
        {
            friendship.End();
            db.Remove(friendship);
        }
        foreach (var group in await db.Set<ChatGroup>().Where(one => one.Members.Contains(id) || one.Invited.Contains(id)).ToListAsync(cancellationToken))
        {
            group.Remove(id, id);
            if (group.Members is [] && !await db.HasReportsAsync(group.Id, cancellationToken)) db.Remove(group);
        }
        await data.EraseAsync(id, cancellationToken);
        player.Leave(clock.GetUtcNow());
        await accounts.DeleteAsync(id, cancellationToken);
        return Success.Value;
    }
}
