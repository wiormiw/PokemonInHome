using Microsoft.EntityFrameworkCore;
using PokemonInHome.Domain.Players;
using PokemonInHome.Domain.Trades;

namespace PokemonInHome.Application.Trades;

internal static class TradeLookup
{
    /// <summary>Finds a trade of this player. The trades of other players do not exist for them.</summary>
    public static Task<TradeOffer?> FindTradeAsync(this DbContext db, TradeOfferId id, PlayerId participant, CancellationToken cancellationToken) =>
        db.Set<TradeOffer>().SingleOrDefaultAsync(
            trade => trade.Id == id && (trade.ProposerId == participant || trade.RecipientId == participant), cancellationToken);
}
