using PokemonInHome.Domain.Pokemon;
using PokemonInHome.Domain.Results;

namespace PokemonInHome.Domain.Tests.Pokemon;

public sealed class NicknameTests
{
    [Theory]
    [InlineData("Sparky", "Sparky")]
    [InlineData("  Señor ⚡  ", "Señor ⚡")]
    [InlineData("12345678901234567890", "12345678901234567890")]
    public void A_nickname_is_trimmed(string text, string expected) =>
        Nickname.Create(text).Value.ShouldBeOfType<Nickname>().Value.ShouldBe(expected);

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("123456789012345678901")]
    [InlineData("Spar\nky")]
    public void Other_nicknames_are_refused(string text) =>
        Nickname.Create(text).Value.ShouldBeOfType<ValidationError>().Errors.Keys.ShouldBe(["nickname"]);
}
