namespace PokemonInHome.Api.Contracts;

public sealed record GroupRequest
{
    /// <summary>1-30 characters.</summary>
    public required string Name { get; init; }
}
