using PokemonInHome.Domain.Encounters;
using PokemonInHome.Domain.Players;
using PokemonInHome.Domain.Species;

namespace PokemonInHome.Domain.Tests.Encounters;

public sealed class EncounterTests
{
    private static readonly DateTimeOffset Now = new(2026, 12, 22, 12, 0, 0, TimeSpan.Zero);

    private static Encounter Start() => Encounter.Start(PlayerId.New(), new SpeciesId(25), 5, new Ivs(1, 2, 3, 4, 5, 6), Now);

    [Fact]
    public void Start_raises_one_event()
    {
        var encounter = Start();

        encounter.DomainEvents.ShouldHaveSingleItem()
            .ShouldBe(new EncounterStarted(encounter.Id.Value, encounter.PlayerId.Value, 25));
    }

    [Fact]
    public void An_encounter_is_active_for_five_minutes()
    {
        var encounter = Start();

        encounter.IsActiveAt(Now.AddMinutes(5).AddSeconds(-1)).ShouldBeTrue();
        encounter.IsActiveAt(Now.AddMinutes(5)).ShouldBeFalse();
    }

    [Fact]
    public void An_abandoned_encounter_is_not_active()
    {
        var encounter = Start();

        encounter.Abandon();

        encounter.IsActiveAt(Now).ShouldBeFalse();
        encounter.State.ShouldBe(EncounterState.Abandoned);
    }

    [Fact]
    public void Ivs_are_0_to_31()
    {
        var random = new Random(1);
        var rolled = Enumerable.Range(0, 2000).Select(_ => Ivs.Roll(random).Hp).ToList();

        rolled.Min().ShouldBe(0);
        rolled.Max().ShouldBe(31);
    }
}
