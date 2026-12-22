using PokemonInHome.Application.Encounters;
using PokemonInHome.Application.Species;
using PokemonInHome.Domain.Species;

namespace PokemonInHome.Api.Tests.Encounters;

public sealed class SpeciesPickerTests
{
    private static SpeciesResponse Species(int id, int captureRate) => new(id, $"Species {id}", "Normal", null, 1, 1, 1, 1, 1, 1, captureRate, Region.Kanto, Place.Meadow, "Water");

    [Theory]
    [InlineData(0, 1)]
    [InlineData(2, 1)]
    [InlineData(3, 2)]
    [InlineData(257, 2)]
    public void The_capture_rate_is_the_weight(int roll, int expectedId) =>
        SpeciesPicker.Pick([Species(1, 3), Species(2, 255)], 0, new FixedRoll(roll)).Id.ShouldBe(expectedId);

    private sealed class FixedRoll(int roll) : Random
    {
        public override int Next(int maxValue)
        {
            maxValue.ShouldBe(258);
            return roll;
        }
    }
}
