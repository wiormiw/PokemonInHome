namespace PokemonInHome.Api.Contracts;

public sealed record RefreshRequest
{
    public required string RefreshToken { get; init; }
}
