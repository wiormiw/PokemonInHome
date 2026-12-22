using System.Globalization;
using System.Security.Cryptography;

namespace PokemonInHome.Domain.Players;

/// <summary>The number in the passport: 8 digits that people can read to each other. The keys of the database stay <see cref="PlayerId"/>.</summary>
public readonly record struct TrainerId(int Value)
{
    // shortcut: a taken number makes the sign-up a conflict, and the next try gets another one. Try again in code after about a million trainers
    public static TrainerId New() => new(RandomNumberGenerator.GetInt32(10_000_000, 100_000_000));

    /// <summary>Reads "4285 1679" the same as "42851679". Null: it is not such a number.</summary>
    public static TrainerId? Read(string text) =>
        text.Replace(" ", "", StringComparison.Ordinal) is { Length: 8 } digits && digits.All(char.IsAsciiDigit) ? new TrainerId(int.Parse(digits, CultureInfo.InvariantCulture)) : null;
}
