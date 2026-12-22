using PokemonInHome.Domain.Encounters;
using PokemonInHome.Domain.Players;
using PokemonInHome.Domain.Results;
using PokemonInHome.Domain.Species;

namespace PokemonInHome.Domain.Tests.Encounters;

public sealed class ThrowTests
{
    private const int Common = 255;
    private const int Rare = 3;

    private static readonly DateTimeOffset Now = new(2026, 12, 22, 12, 0, 0, TimeSpan.Zero);

    private static Encounter Start() => Encounter.Start(PlayerId.New(), new SpeciesId(25), 5, new Ivs(1, 2, 3, 4, 5, 6), Now);

    [Theory]
    [InlineData(Common, 0.899, ThrowOutcome.Caught)]
    [InlineData(Common, 0.900, ThrowOutcome.Missed)]
    [InlineData(Rare, 0.109, ThrowOutcome.Caught)]
    [InlineData(Rare, 0.110, ThrowOutcome.Missed)]
    public void The_chance_depends_on_the_capture_rate(int captureRate, double roll, ThrowOutcome expected) =>
        Start().Throw(captureRate, new Rolls(roll, 0.99), Now).Value.ShouldBe(expected);

    [Theory]
    [InlineData(0.149, ThrowOutcome.Fled, false)]
    [InlineData(0.150, ThrowOutcome.Missed, true)]
    public void After_a_miss_it_can_flee(double roll, ThrowOutcome expected, bool stays)
    {
        var encounter = Start();

        encounter.Throw(Common, new Rolls(0.99, roll), Now).Value.ShouldBe(expected);

        encounter.IsActiveAt(Now).ShouldBe(stays);
    }

    [Fact]
    public void A_catch_ends_the_encounter_and_raises_the_event()
    {
        var encounter = Start();

        encounter.Throw(Common, new Rolls(0), Now);

        encounter.State.ShouldBe(EncounterState.Caught);
        encounter.DomainEvents.OfType<PokemonCaught>().ShouldHaveSingleItem()
            .ShouldBe(new PokemonCaught(encounter.Id.Value, encounter.PlayerId.Value, 25, encounter.CaughtPokemonId!.Value.Value));
        encounter.Throw(Common, new Rolls(0), Now).Value.ShouldBeOfType<ConflictError>().Code.ShouldBe("encounter.not_active");
    }

    [Fact]
    public void After_five_minutes_a_throw_is_refused() =>
        Start().Throw(Common, new Rolls(0), Now.AddMinutes(5)).Value.ShouldBeOfType<ConflictError>().Code.ShouldBe("encounter.expired");

    private sealed class Rolls(params double[] values) : Random
    {
        private int _next;

        public override double NextDouble() => values[_next++];
    }
}
