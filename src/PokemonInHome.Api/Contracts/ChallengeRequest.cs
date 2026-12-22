namespace PokemonInHome.Api.Contracts;

public sealed record ChallengeRequest
{
    /// <summary>The trainer to fight. The name ignores case.</summary>
    public required string Opponent { get; init; }

    /// <summary>1 to 3 of my Pokémon. The first one starts.</summary>
    public required IReadOnlyList<Guid> PokemonIds { get; init; }
}
