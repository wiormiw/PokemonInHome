using PokemonInHome.Domain.Feed;
using PokemonInHome.Domain.Species;

namespace PokemonInHome.Application.Feed.GetFeed;

/// <summary>The client writes the sentence. See <see cref="FeedKind"/> for who did what.</summary>
public sealed record FeedPostResponse(
    Guid Id, FeedKind Kind, string Trainer, string? OtherTrainer, int? SpeciesId, int? OtherSpeciesId, Region? Region, DateTimeOffset At, bool IsShiny, bool IsOtherShiny);
