namespace PokemonInHome.Api.Contracts;

public sealed record FriendRequest
{
    /// <summary>The name, which ignores case, or the trainer ID from the passport.</summary>
    public required string TrainerName { get; init; }
}
