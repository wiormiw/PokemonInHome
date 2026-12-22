namespace PokemonInHome.Api.Contracts;

public sealed record FriendRequest
{
    /// <summary>The name ignores case.</summary>
    public required string TrainerName { get; init; }
}
