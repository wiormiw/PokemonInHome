using PokemonInHome.Domain.Abstractions;
using PokemonInHome.Domain.Players;
using PokemonInHome.Domain.Species;

namespace PokemonInHome.Domain.Feed;

/// <summary>News about a trainer, for the friends of that trainer. It never changes.</summary>
public sealed class FeedPost : AggregateRoot<FeedPostId>
{
    private FeedPost() { }

    public FeedKind Kind { get; private init; }

    public PlayerId PlayerId { get; private init; }

    public PlayerId? OtherPlayerId { get; private init; }

    public SpeciesId? SpeciesId { get; private init; }

    public SpeciesId? OtherSpeciesId { get; private init; }

    public bool IsShiny { get; private init; }

    public bool IsOtherShiny { get; private init; }

    public Region? Region { get; private init; }

    public static FeedPost Create(
        FeedKind kind, PlayerId player, PlayerId? other = null, SpeciesId? species = null, SpeciesId? otherSpecies = null, Region? region = null,
        bool isShiny = false, bool isOtherShiny = false)
    {
        var post = new FeedPost
        {
            Id = FeedPostId.New(),
            Kind = kind,
            PlayerId = player,
            OtherPlayerId = other,
            SpeciesId = species,
            OtherSpeciesId = otherSpecies,
            Region = region,
            IsShiny = isShiny,
            IsOtherShiny = isOtherShiny,
        };
        post.Raise(new FeedPosted(post.Id.Value, player.Value, other?.Value));
        return post;
    }
}
