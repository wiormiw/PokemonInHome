using Microsoft.EntityFrameworkCore;
using PokemonInHome.Application.Abstractions.Identity;
using PokemonInHome.Application.Abstractions.Messaging;
using PokemonInHome.Application.Abstractions.Persistence;
using PokemonInHome.Application.Battles;
using PokemonInHome.Domain.Pokemon;
using PokemonInHome.Domain.Results;
using PokemonInHome.Domain.Trades;

namespace PokemonInHome.Application.Trades.AcceptTrade;

internal sealed class AcceptTradeHandler(DbContext db, ICurrentUser user, IRowLocks locks) : ICommandHandler<AcceptTradeCommand, Success>
{
    public async Task<Result<Success>> Handle(AcceptTradeCommand command, CancellationToken cancellationToken)
    {
        var id = new TradeOfferId(command.TradeId);
        if (await db.FindTradeAsync(id, user.Id, cancellationToken) is not { } trade) return TradeErrors.NotFound(id);

        await locks.ChangeOwnersAsync([trade.OfferedPokemonId, trade.RequestedPokemonId], cancellationToken);
        // A trade for one of these Pokémon can have cancelled this one while we waited for the lock.
        await db.Entry(trade).ReloadAsync(cancellationToken);
        if (await db.IsInBattleAsync([trade.OfferedPokemonId, trade.RequestedPokemonId], cancellationToken)) return OwnedPokemonErrors.InBattle;
        return trade.Accept(user.Id);
    }
}
