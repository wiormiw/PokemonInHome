namespace PokemonInHome.Api.Contracts;

/// <summary>A text, a Pokémon, or both.</summary>
public sealed record MessageRequest
{
    /// <summary>1-300 characters on one line.</summary>
    public string? Text { get; init; }

    /// <summary>One of my own.</summary>
    public Guid? PokemonId { get; init; }
}
