namespace PokemonInHome.Application.Trades;

/// <summary>The open trades that a player sent or received, and the trades that closed last. Newest first.</summary>
public sealed record TradesResponse(IReadOnlyList<TradeResponse> Open, IReadOnlyList<TradeResponse> Closed);
