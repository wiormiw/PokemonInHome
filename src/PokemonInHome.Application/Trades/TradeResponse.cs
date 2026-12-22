namespace PokemonInHome.Application.Trades;

public sealed record TradeResponse(
    Guid Id, string Proposer, string Recipient, string State, TradePokemonResponse Offered, TradePokemonResponse Requested, DateTimeOffset CreatedAt);
