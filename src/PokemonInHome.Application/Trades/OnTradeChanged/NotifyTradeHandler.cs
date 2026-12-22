using PokemonInHome.Application.Events;
using PokemonInHome.Application.Realtime;
using PokemonInHome.Domain.Players;
using PokemonInHome.Domain.Trades;

namespace PokemonInHome.Application.Trades.OnTradeChanged;

/// <summary>A closed trade goes to both players, so all devices of both show it.</summary>
internal sealed class NotifyTradeHandler(IGameNotifier notifier)
    : IOutboxHandler<TradeOffered>, IOutboxHandler<TradeAccepted>, IOutboxHandler<TradeRejected>, IOutboxHandler<TradeCancelled>
{
    public Task Handle(TradeOffered domainEvent, CancellationToken cancellationToken) =>
        notifier.TradeOffered(new PlayerId(domainEvent.RecipientId), domainEvent.TradeId, cancellationToken);

    public async Task Handle(TradeAccepted domainEvent, CancellationToken cancellationToken)
    {
        await notifier.TradeCompleted(new PlayerId(domainEvent.ProposerId), domainEvent.TradeId, cancellationToken);
        await notifier.TradeCompleted(new PlayerId(domainEvent.RecipientId), domainEvent.TradeId, cancellationToken);
    }

    public Task Handle(TradeRejected domainEvent, CancellationToken cancellationToken) =>
        Closed(domainEvent.TradeId, domainEvent.ProposerId, domainEvent.RecipientId, cancellationToken);

    public Task Handle(TradeCancelled domainEvent, CancellationToken cancellationToken) =>
        Closed(domainEvent.TradeId, domainEvent.ProposerId, domainEvent.RecipientId, cancellationToken);

    private async Task Closed(Guid trade, Guid proposer, Guid recipient, CancellationToken cancellationToken)
    {
        await notifier.TradeClosed(new PlayerId(proposer), trade, cancellationToken);
        await notifier.TradeClosed(new PlayerId(recipient), trade, cancellationToken);
    }
}
