using PokemonInHome.Application.Events;
using PokemonInHome.Application.Realtime;
using PokemonInHome.Domain.Players;
using PokemonInHome.Domain.Sightings;

namespace PokemonInHome.Application.Sightings.OnSightingsImported;

internal sealed class NotifyImportHandler(IGameNotifier notifier) : IOutboxHandler<SightingsImported>
{
    public Task Handle(SightingsImported domainEvent, CancellationToken cancellationToken) =>
        notifier.SightingsImported(new PlayerId(domainEvent.UploaderId), domainEvent.ImportId, cancellationToken);
}
