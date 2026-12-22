namespace PokemonInHome.Api.Contracts;

public sealed record GiftRequest
{
    /// <summary>The trainer who gets the Pokémon. The name ignores case.</summary>
    public required string TrainerName { get; init; }
}
