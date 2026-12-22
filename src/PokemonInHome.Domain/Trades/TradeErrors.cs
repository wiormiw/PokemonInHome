using PokemonInHome.Domain.Results;

namespace PokemonInHome.Domain.Trades;

/// <summary>All refusals about trades, in one place. The codes are public API: do not change them.</summary>
public static class TradeErrors
{
    public static NotFoundError NotFound(TradeOfferId id) => new("trade.not_found", $"You have no trade {id}.");

    public static ConflictError NotOpen => new("trade.not_open", "This trade is closed already.");

    public static ConflictError NotAllowed => new("trade.not_allowed", "Only the other player can do this.");
}
