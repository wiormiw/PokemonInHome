using Microsoft.Extensions.DependencyInjection;

namespace PokemonInHome.Api.Tests.Integration;

/// <summary>Who stays in one place meets rare species more often. The sum of all weights shows it, because only the rare ones get heavier.</summary>
public sealed class PatienceTests(ApiFactory factory)
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    [Fact]
    public async Task Rare_species_come_closer_to_a_trainer_who_stays_in_one_place()
    {
        var (clock, dice) = (new ShiftedClock(), new Scale());
        await using var host = factory.WithServices(services => services.AddSingleton<TimeProvider>(clock).AddSingleton<Random>(dice));
        using var player = await host.CreatePlayerAsync(hometown: "Hoenn");
        async Task<int> WeightOf(string place, TimeSpan? pause = null, bool rare = false)
        {
            clock.Offset += pause ?? TimeSpan.FromSeconds(3);
            (dice.Heaviest, dice.First) = (0, rare);
            await (await player.LookAsync(place)).ShouldBe(HttpStatusCode.Created);
            return dice.Heaviest;
        }

        var start = await WeightOf("Forest");
        var step = await WeightOf("Forest") - start;
        step.ShouldBeGreaterThan(0);
        for (var stayed = 2; stayed <= 7; stayed++) (await WeightOf("Forest")).ShouldBe(start + step * Math.Min(stayed, 5));

        await WeightOf("Shore");
        (await WeightOf("Forest")).ShouldBe(start, "somebody who walks around starts again");

        (await WeightOf("Forest", rare: true)).ShouldBe(start + step);
        (await WeightOf("Forest")).ShouldBe(start, "the rare one is found, so the wait starts again");

        (await WeightOf("Forest", TimeSpan.FromMinutes(30))).ShouldBe(start, "nobody was there for half an hour");
    }

    /// <summary>Dice that remember the sum of the weights. They give the first species of the place, Treecko, which is rare, or the last one, Tropius, which is not.</summary>
    private sealed class Scale : Random
    {
        public int Heaviest { get; set; }

        public bool First { get; set; }

        public override double NextDouble() => 0.99;

        public override int Next(int minValue, int maxValue) => minValue;

        public override int Next(int maxValue)
        {
            Heaviest = Math.Max(Heaviest, maxValue);
            return First ? 0 : maxValue - 1;
        }
    }
}
