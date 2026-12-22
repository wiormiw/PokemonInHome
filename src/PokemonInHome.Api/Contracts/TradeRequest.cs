namespace PokemonInHome.Api.Contracts;

public sealed record TradeRequest
{
    /// <summary>One of my Pokémon.</summary>
    public required Guid OfferedPokemonId { get; init; }

    /// <summary>A Pokémon of another player. The offer goes to its owner.</summary>
    public required Guid RequestedPokemonId { get; init; }
}
