using PokemonInHome.Application.Events;
using PokemonInHome.Application.Realtime;
using PokemonInHome.Domain.Players;
using PokemonInHome.Domain.Pokemon;

namespace PokemonInHome.Application.Pokemon.OnPokemonGifted;

internal sealed class NotifyGiftHandler(IGameNotifier notifier) : IOutboxHandler<PokemonGifted>
{
    public Task Handle(PokemonGifted domainEvent, CancellationToken cancellationToken) =>
        notifier.GiftReceived(new PlayerId(domainEvent.RecipientId), domainEvent.PokemonId, cancellationToken);
}
