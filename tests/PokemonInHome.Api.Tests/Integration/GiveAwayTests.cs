using PokemonInHome.Application.Pokedex;
using PokemonInHome.Application.Trades;

namespace PokemonInHome.Api.Tests.Integration;

public sealed class GiveAwayTests(ApiFactory factory)
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private static Task<HttpResponseMessage> Release(TestPlayer player, Guid pokemon) => player.Client.DeleteAsync($"/api/pokemon/{pokemon}", Ct);

    private static Task<HttpResponseMessage> Gift(TestPlayer player, Guid pokemon, string trainerName) =>
        player.Client.PostAsJsonAsync($"/api/pokemon/{pokemon}/gift", new { trainerName }, Ct);

    private static async Task<Guid[]> Collection(TestPlayer player) =>
        [.. (await (await player.Client.GetAsync("/api/pokemon", Ct)).ShouldBe(HttpStatusCode.OK)).GetProperty("items").EnumerateArray().Select(one => one.GetProperty("id").GetGuid())];

    private static async Task<TradesResponse> Trades(TestPlayer player) => (await player.Client.GetFromJsonAsync<TradesResponse>("/api/trades", Ct))!;

    private static async Task Offer(TestPlayer player, Guid offered, Guid requested) =>
        await (await player.Client.PostAsJsonAsync("/api/trades", new { offeredPokemonId = offered, requestedPokemonId = requested }, Ct)).ShouldBe(HttpStatusCode.Created);

    private static async Task<(string, int)[]> Gifts(TestPlayer player) =>
        [.. (await (await player.Client.GetAsync("/api/gifts", Ct)).ShouldBe(HttpStatusCode.OK)).EnumerateArray()
            .Select(gift => (gift.GetProperty("from").GetString()!, gift.GetProperty("speciesId").GetInt32()))];

    [Fact]
    public async Task A_released_pokemon_leaves_the_collection_but_stays_in_old_trades()
    {
        using var ash = await factory.CreatePlayerAsync();
        using var misty = await factory.CreatePlayerAsync();
        await factory.MeetAsync(ash, misty);
        var (pikachu, pidgey, staryu) = (await factory.CatchAsync(ash, 25), await factory.CatchAsync(ash, 16), await factory.CatchAsync(misty, 120));
        await Offer(ash, pikachu, staryu);
        await Offer(misty, staryu, pikachu);

        await (await Release(ash, pikachu)).ShouldBe(HttpStatusCode.NoContent);

        (await Collection(ash)).ShouldBe([pidgey]);
        var trades = await Trades(misty);
        trades.Open.ShouldBeEmpty("the Pikachu is gone");
        trades.Closed.Select(trade => trade.State).ShouldBe(["Cancelled", "Cancelled"]);
        (await (await Release(ash, pikachu)).ShouldBe(HttpStatusCode.NotFound)).Code().ShouldBe("pokemon.not_found");
        var asked = await misty.Client.PostAsJsonAsync("/api/trades", new { offeredPokemonId = staryu, requestedPokemonId = pikachu }, Ct);
        await asked.ShouldBe(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task A_gift_moves_the_pokemon_marks_the_pokedex_and_tells_the_receiver()
    {
        await using var host = factory.OnKestrel();
        using var ash = await factory.CreatePlayerAsync();
        using var misty = await factory.CreatePlayerAsync();
        await factory.MeetAsync(ash, misty);
        var (pikachu, pidgey) = (await factory.CatchAsync(ash, 25), await factory.CatchAsync(ash, 16));
        await using var device = await HubProbe.ConnectAsync(host, misty);

        await (await Gift(ash, pikachu, misty.TrainerName.ToUpperInvariant())).ShouldBe(HttpStatusCode.NoContent);

        (await Collection(ash)).ShouldBe([pidgey]);
        (await Collection(misty)).ShouldBe([pikachu]);
        await device.WaitFor($"GiftReceived {pikachu}");
        await TestHost.EventuallyAsync(async () => (await misty.Client.GetFromJsonAsync<PokedexResponse>("/api/pokedex", Ct))!, pokedex => pokedex.Caught == 1);
        await (await Gift(ash, pikachu, misty.TrainerName)).ShouldBe(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task The_receiver_sees_who_gave_what_newest_first_and_nobody_else_does()
    {
        using var ash = await factory.CreatePlayerAsync();
        using var misty = await factory.CreatePlayerAsync();
        using var brock = await factory.CreatePlayerAsync();
        await factory.MeetAsync(ash, misty, brock);
        var (pikachu, pidgey, onix) = (await factory.CatchAsync(ash, 25), await factory.CatchAsync(ash, 16), await factory.CatchAsync(brock, 95));
        await factory.CatchAsync(ash, 1);
        await factory.CatchAsync(brock, 74);
        await (await Gift(ash, pikachu, misty.TrainerName)).ShouldBe(HttpStatusCode.NoContent);
        await (await Gift(ash, pidgey, brock.TrainerName)).ShouldBe(HttpStatusCode.NoContent);
        await (await Gift(brock, onix, misty.TrainerName)).ShouldBe(HttpStatusCode.NoContent);

        (await Gifts(misty)).ShouldBe([(brock.TrainerName, 95), (ash.TrainerName, 25)]);
        (await Gifts(ash)).ShouldBeEmpty();
    }

    [Fact]
    public async Task The_last_pokemon_stays_also_when_two_requests_come_together()
    {
        using var ash = await factory.CreatePlayerAsync();
        using var misty = await factory.CreatePlayerAsync();
        await factory.MeetAsync(ash, misty);
        for (var round = 0; round < 5; round++)
        {
            while ((await Collection(ash)).Length < 2) await factory.CatchAsync(ash, 25);
            var two = await Collection(ash);

            var responses = await Task.WhenAll(Release(ash, two[0]), Gift(ash, two[1], misty.TrainerName));

            responses.Select(response => response.StatusCode).ShouldBe([HttpStatusCode.NoContent, HttpStatusCode.Conflict], ignoreOrder: true);
            (await responses.Single(response => !response.IsSuccessStatusCode).ShouldBe(HttpStatusCode.Conflict)).Code().ShouldBe("pokemon.last_one");
            (await Collection(ash)).Length.ShouldBe(1);
        }
    }

    [Fact]
    public async Task Only_the_owner_gives_a_pokemon_away_and_only_to_another_trainer()
    {
        using var ash = await factory.CreatePlayerAsync();
        using var misty = await factory.CreatePlayerAsync();
        await factory.MeetAsync(ash, misty);
        var pikachu = await factory.CatchAsync(ash, 25);
        await factory.CatchAsync(ash, 16);

        await (await Release(misty, pikachu)).ShouldBe(HttpStatusCode.NotFound);
        await (await Gift(misty, pikachu, ash.TrainerName)).ShouldBe(HttpStatusCode.NotFound);
        (await (await Gift(ash, pikachu, "Nobody-here")).ShouldBe(HttpStatusCode.NotFound)).Code().ShouldBe("player.not_found");
        (await (await Gift(ash, pikachu, ash.TrainerName)).ShouldBe(HttpStatusCode.BadRequest)).GetProperty("errors").TryGetProperty("trainerName", out _).ShouldBeTrue();
        (await Collection(ash)).Length.ShouldBe(2);
    }
}
