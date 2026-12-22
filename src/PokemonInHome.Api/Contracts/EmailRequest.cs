namespace PokemonInHome.Api.Contracts;

public sealed record EmailRequest
{
    public required string Email { get; init; }
}
