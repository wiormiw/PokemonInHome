using PokemonInHome.Domain.Abstractions;

namespace PokemonInHome.Domain.Trades;

public sealed record TradeRejected(Guid TradeId, Guid ProposerId, Guid RecipientId) : IOutboxEvent;
