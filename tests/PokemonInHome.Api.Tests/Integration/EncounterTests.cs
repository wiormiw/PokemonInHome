using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using PokemonInHome.Application.Encounters;
using PokemonInHome.Domain.Encounters;
using PokemonInHome.Domain.Players;
using PokemonInHome.Domain.Pokedex;
using Serilog.Core;
using Serilog.Events;

namespace PokemonInHome.Api.Tests.Integration;

public sealed class EncounterTests(ApiFactory factory)
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private static Task<HttpResponseMessage> Start(TestPlayer player) => player.LookAsync();

    [Fact]
    public async Task A_meeting_says_how_many_of_the_same_kind_are_in_the_box()
    {
        var clock = new ShiftedClock();
        await using var host = factory.WithServices(services => services.AddSingleton<TimeProvider>(clock));
        using var player = await host.CreatePlayerAsync();
        using var other = await host.CreatePlayerAsync();
        var kinds = await (await player.Client.GetAsync("/api/species", Ct)).ShouldBe(HttpStatusCode.OK);
        foreach (var kind in kinds.EnumerateArray().Where(one => one.GetProperty("region").GetString() == "Kanto" && one.TryGetProperty("place", out var place) && place.GetString() == "Meadow"))
            for (var i = 0; i < 2; i++) await host.CatchAsync(player, kind.GetProperty("id").GetInt32());
        clock.Offset = TimeSpan.FromSeconds(4);

        (await (await player.LookAsync("Meadow")).ShouldBe(HttpStatusCode.Created)).GetProperty("inBox").GetInt32().ShouldBe(2);
        (await (await other.LookAsync("Meadow")).ShouldBe(HttpStatusCode.Created)).GetProperty("inBox").GetInt32().ShouldBe(0);
        (await player.Client.GetFromJsonAsync<EncounterResponse>("/api/encounters/active", Ct))!.InBox.ShouldBe(2);
    }

    [Fact]
    public async Task Starting_an_encounter_marks_the_species_seen()
    {
        using var player = await factory.CreatePlayerAsync();

        var encounter = await (await Start(player)).ShouldBe(HttpStatusCode.Created);

        var id = new PlayerId(player.Id);
        var entry = await factory.QueryAsync(db => db.Set<PokedexEntry>().SingleAsync(entry => entry.PlayerId == id, Ct));
        entry.SpeciesId.Value.ShouldBe(encounter.GetProperty("speciesId").GetInt32());
        entry.CaughtAt.ShouldBeNull();
        encounter.GetProperty("level").GetInt32().ShouldBeInRange(2, 20);
    }

    [Fact]
    public async Task The_active_encounter_can_be_read_again()
    {
        using var player = await factory.CreatePlayerAsync();
        (await (await player.Client.GetAsync("/api/encounters/active", Ct)).ShouldBe(HttpStatusCode.NotFound)).Code().ShouldBe("encounter.none_active");
        var started = await (await Start(player)).ShouldBe(HttpStatusCode.Created);

        var active = (await player.Client.GetFromJsonAsync<EncounterResponse>("/api/encounters/active", Ct)).ShouldNotBeNull();

        active.Id.ShouldBe(started.GetProperty("id").GetGuid());
    }

    [Fact]
    public async Task Starting_again_after_3_seconds_abandons_the_first()
    {
        var clock = new ShiftedClock();
        await using var host = factory.WithServices(services => services.AddSingleton<TimeProvider>(clock));
        using var player = await host.CreatePlayerAsync();
        var first = await (await Start(player)).ShouldBe(HttpStatusCode.Created);
        clock.Offset = TimeSpan.FromSeconds(3);

        var second = await (await Start(player)).ShouldBe(HttpStatusCode.Created);

        var states = await host.QueryAsync(db => db.Set<Encounter>().ToDictionaryAsync(encounter => encounter.Id.Value, encounter => encounter.State, Ct));
        states.ShouldBe(new Dictionary<Guid, EncounterState>
        {
            [first.GetProperty("id").GetGuid()] = EncounterState.Abandoned,
            [second.GetProperty("id").GetGuid()] = EncounterState.Active,
        }, ignoreOrder: true);
    }

    [Fact]
    public async Task Starting_again_within_3_seconds_is_refused()
    {
        using var player = await factory.CreatePlayerAsync();
        await (await Start(player)).ShouldBe(HttpStatusCode.Created);

        (await (await Start(player)).ShouldBe(HttpStatusCode.Conflict)).Code().ShouldBe("encounter.too_soon");
    }

    [Fact]
    public async Task Two_simultaneous_starts_give_one_201_and_one_409()
    {
        using var player = await factory.CreatePlayerAsync();

        var responses = await Task.WhenAll(Start(player), Start(player));

        responses.Select(response => response.StatusCode).ShouldBe([HttpStatusCode.Created, HttpStatusCode.Conflict], ignoreOrder: true);
        var id = new PlayerId(player.Id);
        (await factory.QueryAsync(db => db.Set<Encounter>().CountAsync(encounter => encounter.PlayerId == id, Ct))).ShouldBe(1);
    }

    [Fact]
    public async Task A_start_that_commits_during_another_start_wins()
    {
        // The first start rolls its dice after the cooldown check. The second start runs completely at that moment.
        var (dice, sink) = (new Interrupted(), new MemorySink());
        await using var host = factory.WithServices(services => services.AddSingleton<Random>(dice).AddSingleton<ILogEventSink>(sink));
        using var player = await host.CreatePlayerAsync();
        HttpResponseMessage? second = null;
        dice.Interruption = () => second = Start(player).GetAwaiter().GetResult();

        var first = await Start(player);

        var active = await second.ShouldNotBeNull().ShouldBe(HttpStatusCode.Created);
        (await first.ShouldBe(HttpStatusCode.Conflict)).Code().ShouldBe("encounter.too_soon");
        (await player.Client.GetFromJsonAsync<EncounterResponse>("/api/encounters/active", Ct))!.Id.ShouldBe(active.GetProperty("id").GetGuid());
        sink.Events.Where(entry => entry.Level >= LogEventLevel.Error).Select(entry => entry.RenderMessage(null)).ShouldBeEmpty("a conflict is a normal answer");
    }

    [Fact]
    public async Task The_response_has_no_ivs()
    {
        using var player = await factory.CreatePlayerAsync();

        var encounter = await (await Start(player)).ShouldBe(HttpStatusCode.Created);

        encounter.EnumerateObject().Select(property => property.Name).ShouldBe(["id", "speciesId", "level", "expiresAt", "isShiny", "inBox"], ignoreOrder: true);
    }

    /// <summary>Real dice that run something before the first roll.</summary>
    private sealed class Interrupted : Random
    {
        public Action? Interruption { get; set; }

        public override double NextDouble()
        {
            Interrupt();
            return base.NextDouble();
        }

        public override int Next(int maxValue)
        {
            Interrupt();
            return base.Next(maxValue);
        }

        public override int Next(int minValue, int maxValue)
        {
            Interrupt();
            return base.Next(minValue, maxValue);
        }

        private void Interrupt()
        {
            var interruption = Interruption;
            Interruption = null;
            interruption?.Invoke();
        }
    }
}
