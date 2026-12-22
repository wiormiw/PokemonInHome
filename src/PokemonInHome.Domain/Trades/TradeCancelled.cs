using PokemonInHome.Domain.Abstractions;

namespace PokemonInHome.Domain.Trades;

public sealed record TradeCancelled(Guid TradeId, Guid ProposerId, Guid RecipientId) : IOutboxEvent;
