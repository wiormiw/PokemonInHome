using PokemonInHome.Domain.Results;

namespace PokemonInHome.Domain.Chats;

/// <summary>Trims a text of a player and refuses what does not fit: empty, too long, or with control characters.</summary>
internal static class ChatText
{
    public static Result<string> Read(string? text, string field, int max) =>
        text?.Trim() is { Length: > 0 } trimmed && trimmed.Length <= max && !trimmed.Any(char.IsControl)
            ? trimmed
            : ValidationError.For(field, $"Use 1-{max} characters on one line.");
}
