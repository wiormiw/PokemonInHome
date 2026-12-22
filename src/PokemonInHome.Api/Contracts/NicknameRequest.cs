namespace PokemonInHome.Api.Contracts;

public sealed record NicknameRequest
{
    /// <summary>1-20 characters. Null or empty removes the nickname.</summary>
    public required string? Nickname { get; init; }
}
