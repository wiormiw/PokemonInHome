namespace PokemonInHome.Api.Contracts;

public sealed record ChangePasswordRequest
{
    public required string Current { get; init; }

    public required string Password { get; init; }
}
