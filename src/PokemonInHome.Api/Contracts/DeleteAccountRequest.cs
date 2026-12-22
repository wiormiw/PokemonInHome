namespace PokemonInHome.Api.Contracts;

public sealed record DeleteAccountRequest
{
    public required string Password { get; init; }
}
