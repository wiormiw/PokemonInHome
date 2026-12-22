using System.Text.Json;
using Microsoft.Extensions.DependencyInjection;

namespace PokemonInHome.Api.Tests.Integration;

public sealed class MoveTests(ApiFactory factory)
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private static async Task<JsonElement> Get(TestPlayer player, string path) => await (await player.Client.GetAsync(path, Ct)).ShouldBe(HttpStatusCode.OK);

    private static Task<HttpResponseMessage> Learn(TestPlayer player, Guid pokemon, params string[] moves) =>
        player.Client.PutAsJsonAsync($"/api/pokemon/{pokemon}/moves", new { moves }, Ct);

    private static string?[]? Moves(JsonElement of) => of.TryGetProperty("moves", out var moves) ? [.. moves.EnumerateArray().Select(one => one.GetString())] : null;

    [Fact]
    public async Task The_owner_chooses_three_attacks_for_the_next_battle_and_the_opponent_does_not_see_them()
    {
        using var ash = await factory.CreatePlayerAsync();
        using var misty = await factory.CreatePlayerAsync();
        await factory.MeetAsync(ash, misty);
        await factory.GoOnlineAsync(ash, misty);
        var (pikachu, onix) = (await factory.CatchAsync(ash, 25), await factory.CatchAsync(misty, 95));
        Moves((await Get(ash, "/api/pokemon")).GetProperty("items")[0]).ShouldBeNull("nobody chose yet");

        await (await Learn(misty, pikachu, "Heal", "Slow", "Cover")).ShouldBe(HttpStatusCode.NotFound);
        await (await Learn(ash, pikachu, "Heal", "Slow", "Secondary")).ShouldBe(HttpStatusCode.BadRequest);
        await (await Learn(ash, pikachu, "Heal", "Slow", "Cover")).ShouldBe(HttpStatusCode.NoContent);

        Moves((await Get(ash, "/api/pokemon")).GetProperty("items")[0]).ShouldBe(["Heal", "Slow", "Cover"]);
        Moves((await Get(misty, $"/api/players/{ash.TrainerName}/pokemon")).GetProperty("items")[0]).ShouldBeNull();

        var battle = (await (await ash.Client.PostAsJsonAsync("/api/battles", new { opponent = misty.TrainerName, pokemonIds = new[] { pikachu } }, Ct))
            .ShouldBe(HttpStatusCode.Created)).GetProperty("id").GetGuid();
        await (await misty.Client.PostAsJsonAsync($"/api/battles/{battle}/accept", new { pokemonIds = new[] { onix } }, Ct)).ShouldBe(HttpStatusCode.NoContent);
        var room = await Get(ash, $"/api/battles/{battle}");
        var (mine, its) = (room.GetProperty("challenger").GetProperty("team")[0], room.GetProperty("opponent").GetProperty("team")[0]);
        Moves(mine).ShouldBe(["Heal", "Slow", "Cover"]);
        mine.GetProperty("healsLeft").GetInt32().ShouldBe(2);
        Moves(its).ShouldBeNull();
        its.TryGetProperty("healsLeft", out _).ShouldBeFalse();

        async Task Turn(string hers, string his)
        {
            var turn = (await Get(ash, $"/api/battles/{battle}")).GetProperty("turn").GetInt32();
            foreach (var (player, action) in new[] { (ash, hers), (misty, his) })
                await (await player.Client.PostAsJsonAsync($"/api/battles/{battle}/actions", new { turn, action }, Ct)).ShouldBe(HttpStatusCode.NoContent);
        }
        await (await ash.Client.PostAsJsonAsync($"/api/battles/{battle}/actions", new { turn = 1, action = "Quick" }, Ct)).ShouldBe(HttpStatusCode.Conflict);
        await Turn("Slow", "Quick");
        await Turn("Heal", "Quick");

        // Everything about the fighter is saved between the turns.
        room = await Get(ash, $"/api/battles/{battle}");
        room.GetProperty("challenger").GetProperty("team")[0].GetProperty("healsLeft").GetInt32().ShouldBe(1);
        room.GetProperty("lastTurn").EnumerateArray().ShouldContain(one => one.GetProperty("kind").GetString() == "Heal" && one.GetProperty("healed").GetInt32() > 0);
    }

    [Fact]
    public async Task A_wild_pokemon_has_a_nature_and_keeps_it()
    {
        await using var host = factory.WithServices(services => services.AddSingleton<Random>(new TimidRolls()));
        using var ash = await host.CreatePlayerAsync();
        var encounter = (await (await ash.LookAsync()).ShouldBe(HttpStatusCode.Created)).GetProperty("id").GetGuid();
        await (await ash.Client.PostAsync($"/api/encounters/{encounter}/throws", null, Ct)).ShouldBe(HttpStatusCode.OK);

        var nature = (await Get(ash, "/api/pokemon")).GetProperty("items")[0].GetProperty("nature");

        (nature.GetProperty("name").GetString(), nature.GetProperty("more").GetString(), nature.GetProperty("less").GetString()).ShouldBe(("Timid", "Speed", "Attack"));
    }

    [Fact]
    public async Task A_species_says_the_type_of_its_cover_attack()
    {
        using var ash = await factory.CreatePlayerAsync();

        (await Get(ash, "/api/species"))[24].GetProperty("cover").GetString().ShouldBe("Water");
    }

    /// <summary>The first of everything, and the 11th nature.</summary>
    private sealed class TimidRolls : Random
    {
        public override double NextDouble() => 0;

        public override int Next(int maxValue) => maxValue == 25 ? 10 : 0;

        public override int Next(int minValue, int maxValue) => minValue;
    }
}
