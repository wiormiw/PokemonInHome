using PokemonInHome.Domain.Players;
using PokemonInHome.Domain.Results;

namespace PokemonInHome.Domain.Tests.Players;

public sealed class TrainerNameTests
{
    [Theory]
    [InlineData("Ash")]
    [InlineData("Misty_01")]
    [InlineData("abcdefghijklmnopqrst")]
    public void Letters_digits_and_underscores_are_accepted(string text) =>
        TrainerName.Create(text).Value.ShouldBeOfType<TrainerName>().Value.ShouldBe(text);

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("ab")]
    [InlineData("abcdefghijklmnopqrstu")]
    [InlineData("Ash Ketchum")]
    [InlineData("Ash!")]
    [InlineData("Pokémon")]
    public void Other_names_are_refused(string? text) =>
        TrainerName.Create(text).Value.ShouldBeOfType<ValidationError>().Errors.Keys.ShouldBe(["trainerName"]);

    [Fact]
    public void Names_that_differ_only_in_case_have_the_same_normalized_form() =>
        TrainerName.Create("ASH").Value.ShouldBeOfType<TrainerName>().Normalized
            .ShouldBe(TrainerName.Create("ash").Value.ShouldBeOfType<TrainerName>().Normalized);
}
