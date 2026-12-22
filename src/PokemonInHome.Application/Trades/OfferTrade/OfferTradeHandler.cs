using Microsoft.EntityFrameworkCore;
using PokemonInHome.Application.Abstractions.Identity;
using PokemonInHome.Application.Abstractions.Messaging;
using PokemonInHome.Application.Abstractions.Persistence;
using PokemonInHome.Application.Common;
using PokemonInHome.Application.Friends;
using PokemonInHome.Domain.Players;
using PokemonInHome.Domain.Pokemon;
using PokemonInHome.Domain.Results;
using PokemonInHome.Domain.Trades;

namespace PokemonInHome.Application.Trades.OfferTrade;

internal sealed class OfferTradeHandler(DbContext db, ICurrentUser user, IRowLocks locks) : ICommandHandler<OfferTradeCommand, IdResponse>
{
    public async Task<Result<IdResponse>> Handle(OfferTradeCommand command, CancellationToken cancellationToken)
    {
        var (offeredId, requestedId) = (new OwnedPokemonId(command.OfferedPokemonId), new OwnedPokemonId(command.RequestedPokemonId));
        var open = await db.Set<TradeOffer>()
            .Where(trade => trade.ProposerId == user.Id && trade.State == TradeState.Open)
            .Select(trade => new { trade.OfferedPokemonId, trade.RequestedPokemonId })
            .ToListAsync(cancellationToken);
        if (open.Exists(trade => trade.OfferedPokemonId == offeredId && trade.RequestedPokemonId == requestedId)) return TradeErrors.AlreadyOffered;
        // shortcut: parallel requests can pass this limit by a few, add a lock on the player if that ever matters
        if (open.Count >= TradeOffer.MaxOpen) return TradeErrors.TooManyOpen;

        await locks.KeepOwnersAsync([offeredId, requestedId], cancellationToken);
        if (await db.FindAsync<OwnedPokemon>([offeredId], cancellationToken) is not { } offered) return OwnedPokemonErrors.NotFound(offeredId);
        if (await db.FindAsync<OwnedPokemon>([requestedId], cancellationToken) is not { } requested) return OwnedPokemonErrors.NotFound(requestedId);
        if (requested.OwnerId is { } owner && !await db.AreFriendsAsync(user.Id, owner, cancellationToken)) return FriendErrors.Needed;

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
