using System.Text.Json;
using Microsoft.Extensions.DependencyInjection;

namespace PokemonInHome.Api.Tests.Integration;

public sealed class ShinyTests(ApiFactory factory)
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private static async Task<JsonElement> Get(TestPlayer player, string path) => await (await player.Client.GetAsync(path, Ct)).ShouldBe(HttpStatusCode.OK);

    private static bool Shiny(JsonElement json, string name = "isShiny") => json.GetProperty(name).GetBoolean();

    private static JsonElement Item(JsonElement page, Guid pokemon) => page.GetProperty("items").EnumerateArray().Single(one => one.GetProperty("id").GetGuid() == pokemon);

    [Theory]
    [InlineData(0.0039, true)]
    [InlineData(0.00391, false)]
    public async Task One_in_256_is_shiny(double roll, bool shiny)
    {
        await using var host = factory.WithServices(services => services.AddSingleton<Random>(new AlwaysRolls(roll)));
        using var ash = await host.CreatePlayerAsync();

        Shiny(await (await ash.LookAsync()).ShouldBe(HttpStatusCode.Created)).ShouldBe(shiny);

        Shiny(await Get(ash, "/api/encounters/active")).ShouldBe(shiny);
    }

    [Fact]
    public async Task A_shiny_stays_shiny_with_every_owner_and_friends_read_about_it()
    {
        await using var host = factory.WithServices(services => services.AddSingleton<Random>(new AlwaysRolls(0)));
        using var ash = await host.CreatePlayerAsync();
        using var misty = await host.CreatePlayerAsync();
        await host.MeetAsync(ash, misty);
        await host.GoOnlineAsync(misty);
        var encounter = (await (await ash.LookAsync()).ShouldBe(HttpStatusCode.Created)).GetProperty("id").GetGuid();
        var shiny = (await (await ash.Client.PostAsync($"/api/encounters/{encounter}/throws", null, Ct)).ShouldBe(HttpStatusCode.OK)).GetProperty("pokemonId").GetGuid();
        var (pidgey, staryu) = (await host.CatchAsync(ash, 16), await host.CatchAsync(misty, 120));
        var mine = await Get(ash, "/api/pokemon");
        (Shiny(Item(mine, shiny)), Shiny(Item(mine, pidgey))).ShouldBe((true, false));

        // A gift to Misty, and a trade back to Ash.
        await (await ash.Client.PostAsJsonAsync($"/api/pokemon/{shiny}/gift", new { trainerName = misty.TrainerName }, Ct)).ShouldBe(HttpStatusCode.NoContent);
        Shiny(Item(await Get(misty, "/api/pokemon"), shiny)).ShouldBeTrue();
        var trade = (await (await ash.Client.PostAsJsonAsync("/api/trades", new { offeredPokemonId = pidgey, requestedPokemonId = shiny }, Ct))
            .ShouldBe(HttpStatusCode.Created)).GetProperty("id").GetGuid();
        var offer = (await Get(misty, "/api/trades")).GetProperty("open")[0];
        (Shiny(offer.GetProperty("offered")), Shiny(offer.GetProperty("requested"))).ShouldBe((false, true));
        await (await misty.Client.PostAsync($"/api/trades/{trade}/accept", null, Ct)).ShouldBe(HttpStatusCode.NoContent);

        foreach (var player in new[] { ash, misty })
            (await Get(player, "/api/pokedex")).GetProperty("entries").EnumerateArray().Where(entry => Shiny(entry, "hasShiny")).ShouldHaveSingleItem()
                .GetProperty("speciesId").GetInt32().ShouldBe(1);
        (await Get(misty, "/api/feed")).GetProperty("items").EnumerateArray()
            .Select(post => (post.GetProperty("kind").GetString(), Shiny(post), Shiny(post, "isOtherShiny")))
            .ShouldBe([("Trade", false, true), ("Gift", true, false), ("ShinyCaught", true, false)]);

        var battle = (await (await ash.Client.PostAsJsonAsync("/api/battles", new { opponent = misty.TrainerName, pokemonIds = new[] { shiny } }, Ct))
            .ShouldBe(HttpStatusCode.Created)).GetProperty("id").GetGuid();
        await (await misty.Client.PostAsJsonAsync($"/api/battles/{battle}/accept", new { pokemonIds = new[] { staryu } }, Ct)).ShouldBe(HttpStatusCode.NoContent);
        var room = await Get(misty, $"/api/battles/{battle}");
        (Shiny(room.GetProperty("challenger").GetProperty("team")[0]), Shiny(room.GetProperty("opponent").GetProperty("team")[0])).ShouldBe((true, false));
    }
}
