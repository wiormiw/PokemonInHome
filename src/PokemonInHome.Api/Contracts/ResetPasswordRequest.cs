namespace PokemonInHome.Api.Contracts;

/// <summary>The id and the token are in the link of the email.</summary>
public sealed record ResetPasswordRequest
{
    public required Guid Id { get; init; }

    public required string Token { get; init; }

    public required string Password { get; init; }
}
