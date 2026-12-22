namespace PokemonInHome.Api.Contracts;

public sealed record TeamRequest
{
    /// <summary>1 to 3 of my Pokémon. The first one starts.</summary>
    public required IReadOnlyList<Guid> PokemonIds { get; init; }
}
