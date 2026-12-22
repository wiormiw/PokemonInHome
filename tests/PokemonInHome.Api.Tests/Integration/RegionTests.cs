using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using PokemonInHome.Infrastructure.Persistence;

namespace PokemonInHome.Api.Tests.Integration;

public sealed class RegionTests(ApiFactory factory)
{
    private static readonly int[] KantoLegends = [144, 145, 146, 150, 151];

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    /// <summary>The first species of Kanto that are not legendary.</summary>
    private static IEnumerable<int> Kanto(int count) => Enumerable.Range(1, 151).Except(KantoLegends).Take(count);

    private static async Task<JsonElement> Passport(TestPlayer player) =>
        await (await player.Client.GetAsync("/api/passport", Ct)).ShouldBe(HttpStatusCode.OK);

    private static Task<HttpResponseMessage> Travel(TestPlayer player, string region) =>
        player.Client.PostAsJsonAsync("/api/passport/travel", new { region }, Ct);

    private static Task<HttpResponseMessage> MeetLegend(TestPlayer player) => player.Client.PostAsync("/api/encounters/legend", null, Ct);

    private static async Task<bool> LegendIsNear(TestPlayer player) =>
        (await (await player.Client.GetAsync("/api/encounters/legend", Ct)).ShouldBe(HttpStatusCode.OK)).GetProperty("isNear").GetBoolean();

    [Fact]
    public async Task The_passport_shows_the_trainer_id_and_the_hometown()
    {
        using var player = await factory.CreatePlayerAsync(hometown: "Johto");
        using var other = await factory.CreatePlayerAsync();

        var passport = await Passport(player);

        var id = passport.GetProperty("trainerId").GetInt32();
        id.ShouldBeInRange(10_000_000, 99_999_999);
        id.ShouldNotBe((await Passport(other)).GetProperty("trainerId").GetInt32());
        (await Passport(player)).GetProperty("trainerId").GetInt32().ShouldBe(id);
        passport.GetProperty("trainerName").GetString().ShouldBe(player.TrainerName);
        passport.GetProperty("hometown").GetString().ShouldBe("Johto");
        passport.GetProperty("region").GetString().ShouldBe("Johto");
        passport.GetProperty("openRegions").EnumerateArray().Select(one => one.GetString()).ShouldBe(["Johto"]);
        passport.GetProperty("canOpenRegion").GetBoolean().ShouldBeFalse();
    }

    [Theory]
    [InlineData(null)]
    [InlineData("Alola")]
    public async Task A_trainer_needs_a_hometown_that_exists(string? hometown)
    {
        using var client = factory.CreateApiClient();

        var refused = await client.PostAsJsonAsync("/api/auth/register",
            new { email = $"{Guid.NewGuid():N}@example.com", password = TestPlayer.Password, trainerName = ApiFactory.NewTrainerName(), hometown }, Ct);

        await refused.ShouldBe(HttpStatusCode.BadRequest);
    }

    [Theory]
    [InlineData("Shore", 5, 25, new[] { 158, 159, 160, 183, 184, 186, 194, 195, 199 })]
    [InlineData("Sea", 25, 50, new[] { 170, 171, 211, 222, 223, 224, 226, 230 })]
    public async Task A_place_gives_its_own_pokemon_of_the_region(string place, int min, int max, int[] species)
    {
        var clock = new ShiftedClock();
        await using var host = factory.WithServices(services => services.AddSingleton<TimeProvider>(clock));
        using var player = await host.CreatePlayerAsync(hometown: "Johto");

        for (var i = 1; i <= 15; i++)
        {
            clock.Offset = TimeSpan.FromSeconds(3 * i);
            var found = await (await player.LookAsync(place)).ShouldBe(HttpStatusCode.Created);
            species.ShouldContain(found.GetProperty("speciesId").GetInt32());
            found.GetProperty("level").GetInt32().ShouldBeInRange(min, max);
        }
    }

    [Fact]
    public async Task A_place_that_does_not_exist_is_400()
    {
        using var player = await factory.CreatePlayerAsync();

        await (await player.LookAsync("Moon")).ShouldBe(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task More_than_half_of_every_open_region_opens_the_next_one()
    {
        using var player = await factory.CreatePlayerAsync();
        await factory.KnowsAsync(player, Kanto(75));
        (await (await Travel(player, "Hoenn")).ShouldBe(HttpStatusCode.Conflict)).Code().ShouldBe("region.passport_needed");

        await factory.KnowsAsync(player, [151]);

        (await Passport(player)).GetProperty("canOpenRegion").GetBoolean().ShouldBeTrue();
        await (await Travel(player, "Hoenn")).ShouldBe(HttpStatusCode.NoContent);
        var passport = await Passport(player);
        passport.GetProperty("region").GetString().ShouldBe("Hoenn");
        passport.GetProperty("hometown").GetString().ShouldBe("Kanto");
        passport.GetProperty("openRegions").EnumerateArray().Select(one => one.GetString()).ShouldBe(["Kanto", "Hoenn"]);
        var found = await (await player.LookAsync("Cave")).ShouldBe(HttpStatusCode.Created);
        found.GetProperty("speciesId").GetInt32().ShouldBeInRange(252, 386);

        (await (await Travel(player, "Johto")).ShouldBe(HttpStatusCode.Conflict)).Code().ShouldBe("region.passport_needed");
        await (await Travel(player, "Kanto")).ShouldBe(HttpStatusCode.NoContent);
        await factory.KnowsAsync(player, Enumerable.Range(252, 68));
        await (await Travel(player, "Johto")).ShouldBe(HttpStatusCode.NoContent);
        (await Passport(player)).GetProperty("canOpenRegion").GetBoolean().ShouldBeFalse("all regions are open");
    }

    [Fact]
    public async Task One_passport_opens_one_region_also_with_two_requests_at_once()
    {
        using var player = await factory.CreatePlayerAsync();
        await factory.KnowsAsync(player, Kanto(76));

        var responses = await Task.WhenAll(Travel(player, "Johto"), Travel(player, "Hoenn"));

        responses.Select(response => response.StatusCode).ShouldBe([HttpStatusCode.NoContent, HttpStatusCode.Conflict], ignoreOrder: true);
        (await Passport(player)).GetProperty("openRegions").GetArrayLength().ShouldBe(2);
    }

    [Fact]
    public async Task A_legend_is_earned_with_catches_and_then_comes_near_by_luck()
    {
        var clock = new ShiftedClock();
        await using var host = factory.WithServices(services => services.AddSingleton<TimeProvider>(clock));
        using var player = await host.CreatePlayerAsync();
        async Task Walk(string luck)
        {
            clock.Offset += TimeSpan.FromSeconds(4);
            await (await player.LookAsync("Meadow")).ShouldBe(HttpStatusCode.Created);
            // The end of the number of a meeting is its luck.
            await using var scope = host.Services.CreateAsyncScope();
            await scope.ServiceProvider.GetRequiredService<AppDbContext>().Database.ExecuteSqlAsync(
                $"UPDATE encounters SET id = (left(id::text, 28) || {luck})::uuid WHERE player_id = {player.Id} AND state = 'Active'", Ct);
        }

        // 146 common species and 5 legends: one legend for each 24.3 species.
        await host.KnowsAsync(player, Kanto(24));
        await Walk(luck: "00000000");
        (await LegendIsNear(player)).ShouldBeFalse("luck alone is not enough");
        clock.Offset += TimeSpan.FromSeconds(4);
        (await (await MeetLegend(player)).ShouldBe(HttpStatusCode.Conflict)).Code().ShouldBe("encounter.no_legend");

        await host.KnowsAsync(player, [100]);
        (await LegendIsNear(player)).ShouldBeTrue();
        clock.Offset += TimeSpan.FromSeconds(4);
        var met = await (await MeetLegend(player)).ShouldBe(HttpStatusCode.Created);
        KantoLegends.ShouldContain(met.GetProperty("speciesId").GetInt32());
        met.GetProperty("level").GetInt32().ShouldBe(50);

        clock.Offset += TimeSpan.FromHours(3);
        (await LegendIsNear(player)).ShouldBeFalse("it does not come back with the clock");
        await Walk(luck: "ffffffff");
        (await LegendIsNear(player)).ShouldBeFalse("most meetings bring nothing");

        await Walk(luck: "00000000");
        for (var others = 0; others < 4; others++) await Walk(luck: "ffffffff");
        (await LegendIsNear(player)).ShouldBeTrue("it waits a little, also when something else jumps out on the way");
        await Walk(luck: "ffffffff");
        (await LegendIsNear(player)).ShouldBeFalse("it did not wait for ever");

        await Walk(luck: "00000000");
        await host.KnowsAsync(player, [KantoLegends[0]]);
        (await LegendIsNear(player)).ShouldBeFalse("the first legend is caught, and the second one needs more species");
        await host.KnowsAsync(player, Kanto(50).Skip(24));
        (await LegendIsNear(player)).ShouldBeTrue();
    }
}
