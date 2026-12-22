using PokemonInHome.Domain.Abstractions;

namespace PokemonInHome.Domain.Trades;

public sealed record TradeAccepted(Guid TradeId, Guid ProposerId, Guid RecipientId, Guid OfferedPokemonId, Guid RequestedPokemonId) : IOutboxEvent;
