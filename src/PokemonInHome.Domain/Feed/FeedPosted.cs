using PokemonInHome.Domain.Abstractions;

namespace PokemonInHome.Domain.Feed;

public sealed record FeedPosted(Guid PostId, Guid PlayerId, Guid? OtherPlayerId) : IOutboxEvent;
