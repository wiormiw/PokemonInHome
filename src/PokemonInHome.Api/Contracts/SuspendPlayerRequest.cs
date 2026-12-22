namespace PokemonInHome.Api.Contracts;

public sealed record SuspendPlayerRequest
{
    /// <summary>Null: for ever.</summary>
    public required int? Days { get; init; }

    /// <summary>The player reads it.</summary>
    public required string Reason { get; init; }
}
