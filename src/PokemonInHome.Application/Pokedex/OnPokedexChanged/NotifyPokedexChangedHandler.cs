using PokemonInHome.Application.Events;
using PokemonInHome.Application.Realtime;
using PokemonInHome.Domain.Encounters;
using PokemonInHome.Domain.Players;

namespace PokemonInHome.Application.Pokedex.OnPokedexChanged;

internal sealed class NotifyPokedexChangedHandler(IGameNotifier notifier) : IOutboxHandler<EncounterStarted>, IOutboxHandler<PokemonCaught>
{
    public Task Handle(EncounterStarted domainEvent, CancellationToken cancellationToken) =>
        notifier.PokedexChanged(new PlayerId(domainEvent.PlayerId), cancellationToken);

    public Task Handle(PokemonCaught domainEvent, CancellationToken cancellationToken) =>
        notifier.PokedexChanged(new PlayerId(domainEvent.PlayerId), cancellationToken);
}
