using System.Text.Json;

namespace PokemonInHome.Api.Tests.Integration;

/// <summary>A picture can be drawn by anybody. The code on it leads to what the server knows.</summary>
public sealed class CardTests(ApiFactory factory)
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private static async Task<string> CodeOf(TestPlayer player, Guid pokemon) =>
        (await (await player.Client.PostAsync($"/api/pokemon/{pokemon}/card", null, Ct)).ShouldBe(HttpStatusCode.OK)).GetProperty("code").GetString()!;

    private static async Task<JsonElement> Read(HttpClient client, string code) =>
        await (await client.GetAsync($"/api/cards/{code}", Ct)).ShouldBe(HttpStatusCode.OK);

    [Fact]
    public async Task Everybody_can_check_a_card_and_it_follows_the_pokemon()
    {
        using var ash = await factory.CreatePlayerAsync();
        using var misty = await factory.CreatePlayerAsync();
        await factory.MeetAsync(ash, misty);
        var mewtwo = await factory.CatchAsync(ash, 150);
        await factory.CatchAsync(misty, 120);
        var code = await CodeOf(ash, mewtwo);
        code.ShouldMatch("^[2-9A-HJKMNP-TV-Z]{10}$");
        (await CodeOf(ash, mewtwo)).ShouldBe(code, "one Pokémon has one code");
        using var stranger = factory.CreateApiClient();

        var card = await Read(stranger, code.ToLowerInvariant());

        card.EnumerateObject().Select(property => property.Name).ShouldBe(
            ["code", "speciesId", "speciesName", "level", "isShiny", "isLegend", "isRare", "type1", "caughtBy", "trainerId", "caughtAt", "state"], ignoreOrder: true);
        (card.GetProperty("speciesName").GetString(), card.GetProperty("level").GetInt32(), card.GetProperty("caughtBy").GetString()).ShouldBe(("Mewtwo", 5, ash.TrainerName));
        (card.GetProperty("isLegend").GetBoolean(), card.GetProperty("isRare").GetBoolean(), card.GetProperty("isShiny").GetBoolean()).ShouldBe((true, true, false));
        card.GetProperty("type1").GetString().ShouldBe("Psychic");
        card.GetProperty("state").GetString().ShouldBe("WithTrainer");
        var gyarados = await Read(stranger, await CodeOf(misty, await factory.CatchAsync(misty, 130)));
        (gyarados.GetProperty("type2").GetString(), gyarados.GetProperty("place").GetString()).ShouldBe(("Flying", "Shore"));

        await (await ash.Client.PostAsJsonAsync($"/api/pokemon/{await factory.CatchAsync(ash, 16)}/gift", new { trainerName = misty.TrainerName }, Ct)).ShouldBe(HttpStatusCode.NoContent);
        await factory.CatchAsync(ash, 16);
        await (await ash.Client.PostAsJsonAsync($"/api/pokemon/{mewtwo}/gift", new { trainerName = misty.TrainerName }, Ct)).ShouldBe(HttpStatusCode.NoContent);
        var moved = await Read(stranger, code);
        (moved.GetProperty("state").GetString(), moved.GetProperty("caughtBy").GetString()).ShouldBe(("WithSomebodyElse", ash.TrainerName));
        moved.GetRawText().ShouldNotContain(misty.TrainerName);
        (await CodeOf(misty, mewtwo)).ShouldBe(code);

        await (await misty.Client.DeleteAsync($"/api/pokemon/{mewtwo}", Ct)).ShouldBe(HttpStatusCode.NoContent);
        (await Read(stranger, code)).GetProperty("state").GetString().ShouldBe("Free");
    }

    [Fact]
    public async Task Only_the_owner_makes_a_card_and_a_wrong_code_is_404()
    {
        using var ash = await factory.CreatePlayerAsync();
        using var misty = await factory.CreatePlayerAsync();
        var pikachu = await factory.CatchAsync(ash, 25);

        (await (await misty.Client.PostAsync($"/api/pokemon/{pikachu}/card", null, Ct)).ShouldBe(HttpStatusCode.NotFound)).Code().ShouldBe("pokemon.not_found");
        (await (await misty.Client.GetAsync("/api/cards/AAAAAAAAAA", Ct)).ShouldBe(HttpStatusCode.NotFound)).Code().ShouldBe("card.not_found");
    }
}
