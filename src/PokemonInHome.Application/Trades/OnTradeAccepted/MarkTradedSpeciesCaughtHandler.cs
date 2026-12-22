using Microsoft.EntityFrameworkCore;
using PokemonInHome.Application.Events;
using PokemonInHome.Application.Pokedex;
using PokemonInHome.Domain.Players;
using PokemonInHome.Domain.Pokemon;
using PokemonInHome.Domain.Trades;

namespace PokemonInHome.Application.Trades.OnTradeAccepted;

/// <summary>A traded Pokémon counts as caught for its new owner.</summary>
internal sealed class MarkTradedSpeciesCaughtHandler(DbContext db, TimeProvider clock) : IInTransactionHandler<TradeAccepted>
{
    public async Task Handle(TradeAccepted domainEvent, CancellationToken cancellationToken)
    {
        await Mark(domainEvent.RecipientId, domainEvent.OfferedPokemonId, cancellationToken);
        await Mark(domainEvent.ProposerId, domainEvent.RequestedPokemonId, cancellationToken);
    }

    private async Task Mark(Guid newOwner, Guid pokemonId, CancellationToken cancellationToken)
    {
        var pokemon = await db.FindAsync<OwnedPokemon>([new OwnedPokemonId(pokemonId)], cancellationToken);
        await db.MarkCaughtAsync(new PlayerId(newOwner), pokemon!.SpeciesId, pokemon.IsShiny, clock.GetUtcNow(), cancellationToken);
    }
}
