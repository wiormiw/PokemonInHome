using PokemonInHome.Application.Events;
using PokemonInHome.Application.Realtime;
using PokemonInHome.Domain.Encounters;
using PokemonInHome.Domain.Players;
using PokemonInHome.Domain.Pokemon;
using PokemonInHome.Domain.Trades;

namespace PokemonInHome.Application.Pokedex.OnPokedexChanged;

internal sealed class NotifyPokedexChangedHandler(IGameNotifier notifier)
    : IOutboxHandler<EncounterStarted>, IOutboxHandler<PokemonCaught>, IOutboxHandler<TradeAccepted>, IOutboxHandler<PokemonGifted>
{
    public Task Handle(EncounterStarted domainEvent, CancellationToken cancellationToken) =>
        notifier.PokedexChanged(new PlayerId(domainEvent.PlayerId), cancellationToken);

    public Task Handle(PokemonGifted domainEvent, CancellationToken cancellationToken) =>
        notifier.PokedexChanged(new PlayerId(domainEvent.RecipientId), cancellationToken);

    public async Task Handle(TradeAccepted domainEvent, CancellationToken cancellationToken)
    {
        await notifier.PokedexChanged(new PlayerId(domainEvent.ProposerId), cancellationToken);
        await notifier.PokedexChanged(new PlayerId(domainEvent.RecipientId), cancellationToken);
    }

    public Task Handle(PokemonCaught domainEvent, CancellationToken cancellationToken) =>
        notifier.PokedexChanged(new PlayerId(domainEvent.PlayerId), cancellationToken);
}
