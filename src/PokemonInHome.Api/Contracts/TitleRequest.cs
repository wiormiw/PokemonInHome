namespace PokemonInHome.Api.Contracts;

/// <summary>The body to create or rename a list, or to add an item. The HTTP contract is separate from the commands, so each can change alone.</summary>
public sealed record TitleRequest
{
    /// <summary>1-200 characters.</summary>
    public required string Title { get; init; }
}
