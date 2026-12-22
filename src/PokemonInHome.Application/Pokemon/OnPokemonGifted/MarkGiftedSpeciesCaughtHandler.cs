using Microsoft.EntityFrameworkCore;
using PokemonInHome.Application.Events;
using PokemonInHome.Application.Pokedex;
using PokemonInHome.Domain.Players;
using PokemonInHome.Domain.Pokemon;
using PokemonInHome.Domain.Species;

namespace PokemonInHome.Application.Pokemon.OnPokemonGifted;

/// <summary>A gift counts as caught for its new owner, the same as a trade.</summary>
internal sealed class MarkGiftedSpeciesCaughtHandler(DbContext db, TimeProvider clock) : IInTransactionHandler<PokemonGifted>
{
    public Task Handle(PokemonGifted domainEvent, CancellationToken cancellationToken) =>
        db.MarkCaughtAsync(new PlayerId(domainEvent.RecipientId), new SpeciesId(domainEvent.SpeciesId), clock.GetUtcNow(), cancellationToken);
}
