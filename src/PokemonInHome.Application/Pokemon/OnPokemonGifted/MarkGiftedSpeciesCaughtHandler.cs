using Microsoft.EntityFrameworkCore;
using PokemonInHome.Application.Events;
using PokemonInHome.Application.Pokedex;
using PokemonInHome.Domain.Players;
using PokemonInHome.Domain.Pokemon;

namespace PokemonInHome.Application.Pokemon.OnPokemonGifted;

/// <summary>A gift counts as caught for its new owner, the same as a trade.</summary>
internal sealed class MarkGiftedSpeciesCaughtHandler(DbContext db, TimeProvider clock) : IInTransactionHandler<PokemonGifted>
{
    public async Task Handle(PokemonGifted domainEvent, CancellationToken cancellationToken)
    {
        var pokemon = await db.FindAsync<OwnedPokemon>([new OwnedPokemonId(domainEvent.PokemonId)], cancellationToken);
        await db.MarkCaughtAsync(new PlayerId(domainEvent.RecipientId), pokemon!.SpeciesId, pokemon.IsShiny, clock.GetUtcNow(), cancellationToken);
    }
}
