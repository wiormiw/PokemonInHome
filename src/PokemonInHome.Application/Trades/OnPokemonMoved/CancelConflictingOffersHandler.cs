using Microsoft.EntityFrameworkCore;
using PokemonInHome.Application.Events;
using PokemonInHome.Domain.Pokemon;
using PokemonInHome.Domain.Trades;

namespace PokemonInHome.Application.Trades.OnPokemonMoved;

/// <summary>The Pokémon left its owner, so every other open offer for it is dead. Each one raises TradeCancelled, so its players hear about it.</summary>
internal sealed class CancelConflictingOffersHandler(DbContext db)
    : IInTransactionHandler<TradeAccepted>, IInTransactionHandler<PokemonGifted>, IInTransactionHandler<PokemonReleased>
{
    public Task Handle(TradeAccepted domainEvent, CancellationToken cancellationToken) =>
        Cancel(new TradeOfferId(domainEvent.TradeId), [new(domainEvent.OfferedPokemonId), new(domainEvent.RequestedPokemonId)], cancellationToken);

    public Task Handle(PokemonGifted domainEvent, CancellationToken cancellationToken) => Cancel(null, [new(domainEvent.PokemonId)], cancellationToken);

    public Task Handle(PokemonReleased domainEvent, CancellationToken cancellationToken) => Cancel(null, [new(domainEvent.PokemonId)], cancellationToken);

    private async Task Cancel(TradeOfferId? accepted, OwnedPokemonId[] moved, CancellationToken cancellationToken)
    {
        var conflicting = await db.Set<TradeOffer>()
            .Where(trade => trade.State == TradeState.Open && trade.Id != accepted
                && (moved.Contains(trade.OfferedPokemonId) || moved.Contains(trade.RequestedPokemonId)))
            .ToListAsync(cancellationToken);
        foreach (var trade in conflicting) trade.CancelAsConflicting();
    }
}
