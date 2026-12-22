using PokemonInHome.Application.Events;
using PokemonInHome.Domain.Encounters;
using PokemonInHome.Domain.Players;
using PokemonInHome.Domain.Pokemon;
using PokemonInHome.Domain.Trades;

namespace PokemonInHome.Application.Pokedex.OnPokedexChanged;

internal sealed class InvalidatePokedexHandler(PokedexCache pokedex)
    : IOutboxHandler<EncounterStarted>, IOutboxHandler<PokemonCaught>, IOutboxHandler<TradeAccepted>, IOutboxHandler<PokemonGifted>
{
    public Task Handle(EncounterStarted domainEvent, CancellationToken cancellationToken) => Invalidate(domainEvent.PlayerId, cancellationToken);

    public Task Handle(PokemonCaught domainEvent, CancellationToken cancellationToken) => Invalidate(domainEvent.PlayerId, cancellationToken);

    public Task Handle(PokemonGifted domainEvent, CancellationToken cancellationToken) =>
        Invalidate(domainEvent.RecipientId, cancellationToken);

    public async Task Handle(TradeAccepted domainEvent, CancellationToken cancellationToken)
    {
        await Invalidate(domainEvent.ProposerId, cancellationToken);
        await Invalidate(domainEvent.RecipientId, cancellationToken);
    }

    private Task Invalidate(Guid player, CancellationToken cancellationToken) =>
        pokedex.InvalidateAsync(new PlayerId(player), cancellationToken).AsTask();
}
