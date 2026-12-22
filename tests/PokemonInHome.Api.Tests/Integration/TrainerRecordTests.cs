using System.Text.Json;

namespace PokemonInHome.Api.Tests.Integration;

public sealed class TrainerRecordTests(ApiFactory factory)
{
    private static readonly string[] Counts = ["caught", "shinies", "legends", "trades"];

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private static async Task<JsonElement> Record(TestPlayer player) =>
        await (await player.Client.GetAsync("/api/passport/record", Ct)).ShouldBe(HttpStatusCode.OK);

    private static int[] Numbers(JsonElement record) => [.. Counts.Select(name => record.GetProperty(name).GetInt32())];

    [Fact]
    public async Task A_new_trainer_starts_with_nothing()
    {
        using var player = await factory.CreatePlayerAsync();

        var record = await Record(player);

        Numbers(record).ShouldBe([0, 0, 0, 0]);
        record.GetProperty("since").GetDateTimeOffset().ShouldBe(DateTimeOffset.UtcNow, TimeSpan.FromMinutes(5));
    }

    [Fact]
    public async Task A_catch_counts_for_the_trainer_who_made_it_also_after_it_is_gone()
    {
        using var ash = await factory.CreatePlayerAsync();
        using var misty = await factory.CreatePlayerAsync();
        await factory.MeetAsync(ash, misty);
        var (pikachu, staryu) = (await factory.CatchAsync(ash, 25), await factory.CatchAsync(misty, 120));
        await factory.CatchAsync(ash, 150);
        var (gift, free) = (await factory.CatchAsync(ash, 1), await factory.CatchAsync(ash, 4));

        await (await ash.Client.PostAsJsonAsync($"/api/pokemon/{gift}/gift", new { trainerName = misty.TrainerName }, Ct)).ShouldBe(HttpStatusCode.NoContent);
        await (await ash.Client.DeleteAsync($"/api/pokemon/{free}", Ct)).ShouldBe(HttpStatusCode.NoContent);
        var offer = await ash.Client.PostAsJsonAsync("/api/trades", new { offeredPokemonId = pikachu, requestedPokemonId = staryu }, Ct);
        var trade = (await offer.ShouldBe(HttpStatusCode.Created)).GetProperty("id").GetGuid();
        Numbers(await Record(ash)).ShouldBe([4, 0, 1, 0], "an open trade does not count");
        await (await misty.Client.PostAsync($"/api/trades/{trade}/accept", null, Ct)).ShouldBe(HttpStatusCode.NoContent);

        Numbers(await Record(ash)).ShouldBe([4, 0, 1, 1]);
        Numbers(await Record(misty)).ShouldBe([1, 0, 0, 1]);
    }
}
