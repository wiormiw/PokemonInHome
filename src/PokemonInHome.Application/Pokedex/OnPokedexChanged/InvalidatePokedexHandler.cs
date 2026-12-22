using PokemonInHome.Application.Events;
using PokemonInHome.Domain.Encounters;
using PokemonInHome.Domain.Players;

namespace PokemonInHome.Application.Pokedex.OnPokedexChanged;

internal sealed class InvalidatePokedexHandler(PokedexCache pokedex) : IOutboxHandler<EncounterStarted>, IOutboxHandler<PokemonCaught>
{
    public Task Handle(EncounterStarted domainEvent, CancellationToken cancellationToken) => Invalidate(domainEvent.PlayerId, cancellationToken);

    public Task Handle(PokemonCaught domainEvent, CancellationToken cancellationToken) => Invalidate(domainEvent.PlayerId, cancellationToken);

    private Task Invalidate(Guid player, CancellationToken cancellationToken) =>
        pokedex.InvalidateAsync(new PlayerId(player), cancellationToken).AsTask();
}
