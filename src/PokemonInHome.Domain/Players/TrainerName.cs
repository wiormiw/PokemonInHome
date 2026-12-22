using PokemonInHome.Domain.Results;

namespace PokemonInHome.Domain.Players;

/// <summary>
/// The public name of a player: 3-20 ASCII letters, digits or underscores, so it is safe in a URL.
/// The only way to make one is <see cref="Create"/>, so every <see cref="TrainerName"/> in the system is valid.
/// </summary>
public sealed record TrainerName
{
    public const int MinLength = 3;
    public const int MaxLength = 20;

    private TrainerName(string value) => Value = value;

    public string Value { get; }

    /// <summary>Names are unique without case: "Ash" and "ash" are the same player.</summary>
    public string Normalized => Value.ToUpperInvariant();

    public static Result<TrainerName> Create(string? text) =>
        text is { Length: >= MinLength and <= MaxLength } && text.All(c => char.IsAsciiLetterOrDigit(c) || c == '_')
            ? new TrainerName(text)
            : ValidationError.For("trainerName", $"Use {MinLength}-{MaxLength} letters, digits or underscores.");

    public override string ToString() => Value;
}
