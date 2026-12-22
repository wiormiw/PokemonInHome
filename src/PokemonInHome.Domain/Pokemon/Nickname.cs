using PokemonInHome.Domain.Results;

namespace PokemonInHome.Domain.Pokemon;

/// <summary>A name that a player gave to a Pokémon: trimmed, 1-20 characters, no control characters.</summary>
public sealed record Nickname
{
    public const int MaxLength = 20;

    private Nickname(string value) => Value = value;

    public string Value { get; }

    public static Result<Nickname> Create(string text)
    {
        var trimmed = text.Trim();
        return trimmed.Length is 0 or > MaxLength || trimmed.Any(char.IsControl)
            ? ValidationError.For("nickname", $"Use 1-{MaxLength} characters on one line.")
            : new Nickname(trimmed);
    }

    public override string ToString() => Value;
}
