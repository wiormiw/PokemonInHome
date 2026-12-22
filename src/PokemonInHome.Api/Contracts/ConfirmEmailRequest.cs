namespace PokemonInHome.Api.Contracts;

/// <summary>The id and the token are in the link of the email.</summary>
public sealed record ConfirmEmailRequest
{
    public required Guid Id { get; init; }

    public required string Token { get; init; }
}
