using System.Text.Json;

namespace PokemonInHome.Api.Tests.Integration;

public sealed class FeedTests(ApiFactory factory)
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private static async Task<JsonElement[]> Feed(TestPlayer player, string query = "") =>
        [.. (await (await player.Client.GetAsync($"/api/feed{query}", Ct)).ShouldBe(HttpStatusCode.OK)).GetProperty("items").EnumerateArray()];

    private static string? Text(JsonElement post, string name) => post.TryGetProperty(name, out var value) ? value.ToString() : null;

    [Fact]
    public async Task Friends_see_what_happened_and_strangers_do_not()
    {
        await using var host = factory.OnKestrel();
        using var ash = await factory.CreatePlayerAsync();
        using var misty = await factory.CreatePlayerAsync();
        using var brock = await factory.CreatePlayerAsync();
        using var stranger = await factory.CreatePlayerAsync();
        await factory.MeetAsync(ash, misty);
        // Brock knows only Misty.
        await factory.MeetAsync(misty, brock);
        await factory.GoOnlineAsync(misty);
        await using var brocks = await HubProbe.ConnectAsync(host, brock);
        await using var strangers = await HubProbe.ConnectAsync(host, stranger);
        var (pikachu, pidgey, staryu, onix) = (
            await factory.CatchAsync(ash, 25), await factory.CatchAsync(ash, 16), await factory.CatchAsync(misty, 120), await factory.CatchAsync(misty, 95));

        var trade = await (await ash.Client.PostAsJsonAsync("/api/trades", new { offeredPokemonId = pikachu, requestedPokemonId = staryu }, Ct)).ShouldBe(HttpStatusCode.Created);
        await (await misty.Client.PostAsync($"/api/trades/{trade.GetProperty("id").GetGuid()}/accept", null, Ct)).ShouldBe(HttpStatusCode.NoContent);
        await (await ash.Client.PostAsJsonAsync($"/api/pokemon/{pidgey}/gift", new { trainerName = misty.TrainerName }, Ct)).ShouldBe(HttpStatusCode.NoContent);
        var battle = (await (await ash.Client.PostAsJsonAsync("/api/battles", new { opponent = misty.TrainerName, pokemonIds = new[] { staryu } }, Ct))
            .ShouldBe(HttpStatusCode.Created)).GetProperty("id").GetGuid();
        await (await misty.Client.PostAsJsonAsync($"/api/battles/{battle}/accept", new { pokemonIds = new[] { onix } }, Ct)).ShouldBe(HttpStatusCode.NoContent);
        await (await ash.Client.PostAsync($"/api/battles/{battle}/forfeit", null, Ct)).ShouldBe(HttpStatusCode.NoContent);

        var feed = await Feed(brock);

        feed.Select(post => (Text(post, "kind"), Text(post, "trainer"), Text(post, "otherTrainer"), Text(post, "speciesId"), Text(post, "otherSpeciesId"))).ShouldBe(
        [
            ("BattleWon", misty.TrainerName, ash.TrainerName, null, null),
            ("Gift", ash.TrainerName, misty.TrainerName, "16", null),
            ("Trade", ash.TrainerName, misty.TrainerName, "25", "120"),
        ]);
        (await Feed(ash)).Length.ShouldBe(3);
        (await Feed(brock, "?page=2&pageSize=2")).ShouldHaveSingleItem();
        (await Feed(stranger)).ShouldBeEmpty();
        await brocks.WaitFor("FeedChanged", times: 3);
        strangers.Messages.ShouldBeEmpty();
    }

    [Fact]
    public async Task A_legend_and_a_new_region_are_news_and_a_common_catch_is_not()
    {
        using var ash = await factory.CreatePlayerAsync();
        using var misty = await factory.CreatePlayerAsync();
        await factory.MeetAsync(ash, misty);

        await factory.CatchAsync(ash, 16);
        await factory.CatchAsync(ash, 150);
        await factory.KnowsAsync(ash, Enumerable.Range(1, 80));
        foreach (var region in new[] { "Johto", "Kanto" })
            await (await ash.Client.PostAsJsonAsync("/api/passport/travel", new { region }, Ct)).ShouldBe(HttpStatusCode.NoContent);

        (await Feed(misty)).Select(post => (Text(post, "kind"), Text(post, "speciesId"), Text(post, "region"))).ShouldBe(
            [("RegionOpened", null, "Johto"), ("LegendCaught", "150", null)]);
    }

    [Fact]
    public async Task A_declined_challenge_is_not_news()
    {
        using var ash = await factory.CreatePlayerAsync();
        using var misty = await factory.CreatePlayerAsync();
        await factory.MeetAsync(ash, misty);
        await factory.GoOnlineAsync(misty);
        // Without a Pokémon the answer is no before she can say it.
        await factory.CatchAsync(misty, 120);
        var battle = (await (await ash.Client.PostAsJsonAsync("/api/battles", new { opponent = misty.TrainerName, pokemonIds = new[] { await factory.CatchAsync(ash, 25) } }, Ct))
            .ShouldBe(HttpStatusCode.Created)).GetProperty("id").GetGuid();

        await (await misty.Client.PostAsync($"/api/battles/{battle}/decline", null, Ct)).ShouldBe(HttpStatusCode.NoContent);

        (await Feed(ash)).ShouldBeEmpty();
    }
}
