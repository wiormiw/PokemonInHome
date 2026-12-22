namespace PokemonInHome.Domain.Feed;

public readonly record struct FeedPostId(Guid Value)
{
    public static FeedPostId New() => new(Guid.CreateVersion7());

    public override string ToString() => Value.ToString();
}
