using Microsoft.EntityFrameworkCore;
using PokemonInHome.Application.Events;
using PokemonInHome.Domain.Pokemon;
using PokemonInHome.Domain.Trades;

namespace PokemonInHome.Application.Trades.OnTradeAccepted;

/// <summary>Both Pokémon have new owners, so every other open offer for them is dead. Each one raises TradeCancelled, so its players hear about it.</summary>
internal sealed class CancelConflictingOffersHandler(DbContext db) : IInTransactionHandler<TradeAccepted>
{
    public async Task Handle(TradeAccepted domainEvent, CancellationToken cancellationToken)
    {
        var accepted = new TradeOfferId(domainEvent.TradeId);
        OwnedPokemonId[] moved = [new(domainEvent.OfferedPokemonId), new(domainEvent.RequestedPokemonId)];
        var conflicting = await db.Set<TradeOffer>()
            .Where(trade => trade.State == TradeState.Open && trade.Id != accepted
                && (moved.Contains(trade.OfferedPokemonId) || moved.Contains(trade.RequestedPokemonId)))
            .ToListAsync(cancellationToken);
        foreach (var trade in conflicting) trade.CancelAsConflicting();
    }
}
