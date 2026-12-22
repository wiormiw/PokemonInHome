using Microsoft.EntityFrameworkCore;
using PokemonInHome.Application.Events;
using PokemonInHome.Domain.Abstractions;
using PokemonInHome.Domain.Players;
using PokemonInHome.Domain.Pokemon;
using PokemonInHome.Domain.Trades;

namespace PokemonInHome.Application.Trades.OnTradeAccepted;

/// <summary>Checks the owners again: a Pokémon can move between the offer and the answer. The row version catches a move at the same moment.</summary>
internal sealed class SwapOwnersHandler(DbContext db) : IInTransactionHandler<TradeAccepted>
{
    public async Task Handle(TradeAccepted domainEvent, CancellationToken cancellationToken)
    {
        var (proposer, recipient) = (new PlayerId(domainEvent.ProposerId), new PlayerId(domainEvent.RecipientId));
        var offered = await db.FindAsync<OwnedPokemon>([new OwnedPokemonId(domainEvent.OfferedPokemonId)], cancellationToken);
        var requested = await db.FindAsync<OwnedPokemon>([new OwnedPokemonId(domainEvent.RequestedPokemonId)], cancellationToken);
        if (offered?.OwnerId != proposer || requested?.OwnerId != recipient)
            throw new DomainException("trade.pokemon_moved", "One of the Pokémon has a different owner now.");

        offered.TransferTo(recipient);
        requested.TransferTo(proposer);
    }
}
