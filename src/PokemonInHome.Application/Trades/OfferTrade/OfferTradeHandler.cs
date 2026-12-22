using Microsoft.EntityFrameworkCore;
using PokemonInHome.Application.Abstractions.Identity;
using PokemonInHome.Application.Abstractions.Messaging;
using PokemonInHome.Application.Common;
using PokemonInHome.Domain.Pokemon;
using PokemonInHome.Domain.Results;
using PokemonInHome.Domain.Trades;

namespace PokemonInHome.Application.Trades.OfferTrade;

internal sealed class OfferTradeHandler(DbContext db, ICurrentUser user) : ICommandHandler<OfferTradeCommand, IdResponse>
{
    public async Task<Result<IdResponse>> Handle(OfferTradeCommand command, CancellationToken cancellationToken)
    {
        var (offeredId, requestedId) = (new OwnedPokemonId(command.OfferedPokemonId), new OwnedPokemonId(command.RequestedPokemonId));
        if (await db.FindAsync<OwnedPokemon>([offeredId], cancellationToken) is not { } offered) return OwnedPokemonErrors.NotFound(offeredId);
        if (await db.FindAsync<OwnedPokemon>([requestedId], cancellationToken) is not { } requested) return OwnedPokemonErrors.NotFound(requestedId);

        switch (TradeOffer.Create(user.Id, offered, requested))
        {
            case TradeOffer trade:
                db.Add(trade);
                return new IdResponse(trade.Id.Value);
            case Error error:
                return error;
            default:
                throw new InvalidOperationException("A result is a value or an error.");
        }
    }
}
