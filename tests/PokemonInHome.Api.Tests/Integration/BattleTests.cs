using System.Text.Json;
using Microsoft.Extensions.DependencyInjection;

namespace PokemonInHome.Api.Tests.Integration;

public sealed class BattleTests(ApiFactory factory)
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private static Task<HttpResponseMessage> Challenge(TestPlayer player, TestPlayer opponent, params Guid[] team) =>
        player.Client.PostAsJsonAsync("/api/battles", new { opponent = opponent.TrainerName, pokemonIds = team }, Ct);

    private static Task<HttpResponseMessage> Accept(TestPlayer player, Guid battle, params Guid[] team) =>
        player.Client.PostAsJsonAsync($"/api/battles/{battle}/accept", new { pokemonIds = team }, Ct);

    private static Task<HttpResponseMessage> Choose(TestPlayer player, Guid battle, int turn, string action) =>
        player.Client.PostAsJsonAsync($"/api/battles/{battle}/actions", new { turn, action }, Ct);

    private static async Task<JsonElement> Read(TestPlayer player, Guid battle) =>
        await (await player.Client.GetAsync($"/api/battles/{battle}", Ct)).ShouldBe(HttpStatusCode.OK);

    private static async Task<Guid> Challenged(TestPlayer player, TestPlayer opponent, params Guid[] team) =>
        (await (await Challenge(player, opponent, team)).ShouldBe(HttpStatusCode.Created)).GetProperty("id").GetGuid();

    private static async Task<Guid> Started(TestPlayer ash, Guid[] hers, TestPlayer misty, Guid[] his)
    {
        var battle = await Challenged(ash, misty, hers);
        await (await Accept(misty, battle, his)).ShouldBe(HttpStatusCode.NoContent);
        return battle;
    }

    [Fact]
    public async Task Two_players_fight_until_one_wins()
    {
        await using var host = factory.OnKestrel();
        using var ash = await factory.CreatePlayerAsync();
        using var misty = await factory.CreatePlayerAsync();
        await factory.MeetAsync(ash, misty);
        await factory.GoOnlineAsync(ash, misty);
        var (mewtwo, magikarp) = (await factory.CatchAsync(ash, 150), await factory.CatchAsync(misty, 129));
        await using var mistys = await HubProbe.ConnectAsync(host, misty);

        var battle = await Challenged(ash, misty, mewtwo);
        await mistys.WaitFor($"BattleChallenged {battle}");
        (await Read(misty, battle)).GetProperty("challenger").GetProperty("team").GetArrayLength().ShouldBe(0, "the opponent picks a team without seeing this one");
        await (await Accept(misty, battle, magikarp)).ShouldBe(HttpStatusCode.NoContent);
        await mistys.WaitFor($"BattleChanged {battle}");

        // Both choose at the same moment, which is normal in a battle, so neither can get a conflict.
        for (var turn = 1; turn <= 20 && (await Read(ash, battle)).GetProperty("state").GetString() == "Active"; turn++)
            foreach (var response in await Task.WhenAll(Choose(ash, battle, turn, "Primary"), Choose(misty, battle, turn, "Quick")))
                await response.ShouldBe(HttpStatusCode.NoContent);

        var end = await Read(misty, battle);
        (end.GetProperty("state").GetString(), end.GetProperty("winner").GetString()).ShouldBe(("Finished", ash.TrainerName));
        end.GetProperty("lastTurn").EnumerateArray().Last().GetProperty("kind").GetString().ShouldBe("Faint");
        var listed = await (await ash.Client.GetAsync("/api/battles", Ct)).ShouldBe(HttpStatusCode.OK);
        listed.GetProperty("finished").EnumerateArray().Single().GetProperty("id").GetGuid().ShouldBe(battle);
    }

    [Fact]
    public async Task The_record_shows_wins_losses_and_both_teams_only_after_the_end()
    {
        using var ash = await factory.CreatePlayerAsync();
        using var misty = await factory.CreatePlayerAsync();
        await factory.MeetAsync(ash, misty);
        await factory.GoOnlineAsync(ash, misty);
        Guid[] hers = [await factory.CatchAsync(ash, 25), await factory.CatchAsync(ash, 16)];
        var onix = await factory.CatchAsync(misty, 95);
        async Task<JsonElement> List(TestPlayer player) => await (await player.Client.GetAsync("/api/battles", Ct)).ShouldBe(HttpStatusCode.OK);
        static (int Won, int Lost, int Drawn) Record(JsonElement list) =>
            (list.GetProperty("won").GetInt32(), list.GetProperty("lost").GetInt32(), list.GetProperty("drawn").GetInt32());
        Record(await List(ash)).ShouldBe((0, 0, 0));

        var battle = await Challenged(ash, misty, hers);
        (await List(misty)).GetProperty("open").EnumerateArray().Single().TryGetProperty("challengerTeam", out _)
            .ShouldBeFalse("the opponent picks a team without seeing this one");
        await (await Accept(misty, battle, onix)).ShouldBe(HttpStatusCode.NoContent);
        Record(await List(ash)).ShouldBe((0, 0, 0), "a battle that runs does not count");
        await (await misty.Client.PostAsync($"/api/battles/{battle}/forfeit", null, Ct)).ShouldBe(HttpStatusCode.NoContent);

        var (winner, loser) = (await List(ash), await List(misty));
        Record(winner).ShouldBe((1, 0, 0));
        Record(loser).ShouldBe((0, 1, 0));
        var ended = winner.GetProperty("finished").EnumerateArray().Single();
        ended.GetProperty("challengerTeam").EnumerateArray().Select(one => one.GetProperty("speciesId").GetInt32()).ShouldBe([25, 16]);
        ended.GetProperty("opponentTeam").EnumerateArray().Select(one => one.GetProperty("speciesId").GetInt32()).ShouldBe([95]);
        ended.GetProperty("opponentTeam")[0].GetProperty("hasFainted").GetBoolean().ShouldBeFalse();
    }

    [Fact]
    public async Task The_box_for_a_battle_starts_with_the_last_team_and_then_the_ones_that_fight_often()
    {
        using var ash = await factory.CreatePlayerAsync();
        using var misty = await factory.CreatePlayerAsync();
        await factory.MeetAsync(ash, misty);
        await factory.GoOnlineAsync(ash, misty);
        var onix = await factory.CatchAsync(misty, 95);
        var (often, once, last, first, never) = (
            await factory.CatchAsync(ash, 1), await factory.CatchAsync(ash, 4), await factory.CatchAsync(ash, 7), await factory.CatchAsync(ash, 10), await factory.CatchAsync(ash, 13));
        async Task<Guid[]> Box(TestPlayer player) => [.. (await (await player.Client.GetAsync("/api/pokemon?forBattle=true", Ct)).ShouldBe(HttpStatusCode.OK))
            .GetProperty("items").EnumerateArray().Select(one => one.GetProperty("id").GetGuid())];
        async Task<Guid[]> LastTeam(TestPlayer player) => [.. (await (await player.Client.GetAsync("/api/battles", Ct)).ShouldBe(HttpStatusCode.OK))
            .GetProperty("lastTeam").EnumerateArray().Select(one => one.GetGuid())];
        (await Box(ash)).ShouldBe([never, first, last, once, often], "newest first, before the first battle");
        (await LastTeam(ash)).ShouldBeEmpty();

        foreach (var team in (Guid[][])[[often, once], [often], [first, last]])
        {
            var battle = await Started(ash, team, misty, [onix]);
            await (await misty.Client.PostAsync($"/api/battles/{battle}/forfeit", null, Ct)).ShouldBe(HttpStatusCode.NoContent);
        }
        // A challenge that nobody accepted is not a battle.
        await Challenged(ash, misty, never);

        (await Box(ash)).ShouldBe([first, last, often, once, never]);
        (await LastTeam(ash)).ShouldBe([first, last]);
        (await Box(misty)).ShouldBe([onix]);
    }

    [Fact]
    public async Task A_pokemon_in_a_battle_cannot_leave_and_can_after_it()
    {
        using var ash = await factory.CreatePlayerAsync();
        using var misty = await factory.CreatePlayerAsync();
        await factory.MeetAsync(ash, misty);
        await factory.GoOnlineAsync(ash, misty);
        var (pikachu, pidgey) = (await factory.CatchAsync(ash, 25), await factory.CatchAsync(ash, 16));
        var (staryu, onix) = (await factory.CatchAsync(misty, 120), await factory.CatchAsync(misty, 95));
        var trade = (await (await ash.Client.PostAsJsonAsync("/api/trades", new { offeredPokemonId = pikachu, requestedPokemonId = staryu }, Ct))
            .ShouldBe(HttpStatusCode.Created)).GetProperty("id").GetGuid();
        var battle = await Started(ash, [pikachu], misty, [onix]);

        foreach (var refused in new[]
        {
            await misty.Client.PostAsync($"/api/trades/{trade}/accept", null, Ct),
            await ash.Client.DeleteAsync($"/api/pokemon/{pikachu}", Ct),
            await ash.Client.PostAsJsonAsync($"/api/pokemon/{pikachu}/gift", new { trainerName = misty.TrainerName }, Ct),
        })
            (await refused.ShouldBe(HttpStatusCode.Conflict)).Code().ShouldBe("pokemon.in_battle");
        await (await ash.Client.DeleteAsync($"/api/pokemon/{pidgey}", Ct)).ShouldBe(HttpStatusCode.NoContent);

        await (await ash.Client.PostAsync($"/api/battles/{battle}/forfeit", null, Ct)).ShouldBe(HttpStatusCode.NoContent);
        await (await misty.Client.PostAsync($"/api/trades/{trade}/accept", null, Ct)).ShouldBe(HttpStatusCode.NoContent);
    }

    [Fact]
    public async Task A_trade_and_a_battle_at_the_same_moment_never_both_get_the_pokemon()
    {
        using var ash = await factory.CreatePlayerAsync();
        using var misty = await factory.CreatePlayerAsync();
        using var brock = await factory.CreatePlayerAsync();
        await factory.MeetAsync(ash, misty, brock);
        await factory.GoOnlineAsync(ash, misty, brock);
        for (var round = 0; round < 10; round++)
        {
            var (pikachu, staryu, onix) = (await factory.CatchAsync(ash, 25), await factory.CatchAsync(misty, 120), await factory.CatchAsync(brock, 95));
            var trade = (await (await ash.Client.PostAsJsonAsync("/api/trades", new { offeredPokemonId = pikachu, requestedPokemonId = staryu }, Ct))
                .ShouldBe(HttpStatusCode.Created)).GetProperty("id").GetGuid();
            var battle = await Challenged(ash, brock, pikachu);

            var (traded, fought) = (misty.Client.PostAsync($"/api/trades/{trade}/accept", null, Ct), Accept(brock, battle, onix));
            var codes = new[] { (await traded).StatusCode, (await fought).StatusCode };

            codes.ShouldBe([HttpStatusCode.NoContent, HttpStatusCode.Conflict], ignoreOrder: true);
            var end = codes[1] == HttpStatusCode.NoContent ? "forfeit" : "decline";
            await (await ash.Client.PostAsync($"/api/battles/{battle}/{end}", null, Ct)).ShouldBe(HttpStatusCode.NoContent);
        }
    }

    [Fact]
    public async Task A_trainer_without_pokemon_says_no_at_once_and_both_hear_it()
    {
        await using var host = factory.OnKestrel();
        using var ash = await factory.CreatePlayerAsync();
        using var misty = await factory.CreatePlayerAsync();
        await factory.MeetAsync(ash, misty);
        await factory.GoOnlineAsync(ash, misty);
        var pikachu = await factory.CatchAsync(ash, 25);
        await using var ashs = await HubProbe.ConnectAsync(host, ash);
        await using var mistys = await HubProbe.ConnectAsync(host, misty);

        var battle = await Challenged(ash, misty, pikachu);

        await mistys.WaitFor($"BattleChallenged {battle}");
        await ashs.WaitFor($"BattleChanged {battle}");
        (await Read(ash, battle)).GetProperty("state").GetString().ShouldBe("NoTeam");
        // It does not count as the one open challenge, and with a Pokémon the next one waits for an answer.
        await factory.CatchAsync(misty, 120);
        (await Read(ash, await Challenged(ash, misty, pikachu))).GetProperty("state").GetString().ShouldBe("Pending");
    }

    [Fact]
    public async Task A_player_fights_one_battle_at_a_time()
    {
        using var ash = await factory.CreatePlayerAsync();
        using var misty = await factory.CreatePlayerAsync();
        using var brock = await factory.CreatePlayerAsync();
        await factory.MeetAsync(ash, misty, brock);
        await factory.GoOnlineAsync(ash, misty, brock);
        var (pikachu, staryu, onix) = (await factory.CatchAsync(ash, 25), await factory.CatchAsync(misty, 120), await factory.CatchAsync(brock, 95));
        // Ash challenges Misty, and Brock challenges Ash. Both are accepted at the same moment.
        var (first, second) = (await Challenged(ash, misty, pikachu), await Challenged(brock, ash, onix));
        (await (await Challenge(ash, brock, pikachu)).ShouldBe(HttpStatusCode.Conflict)).Code().ShouldBe("battle.already_challenged");

        var responses = await Task.WhenAll(Accept(misty, first, staryu), Accept(ash, second, pikachu));

        responses.Select(response => response.StatusCode).ShouldBe([HttpStatusCode.NoContent, HttpStatusCode.Conflict], ignoreOrder: true);
        (await responses.Single(response => !response.IsSuccessStatusCode).ShouldBe(HttpStatusCode.Conflict)).Code().ShouldBe("battle.already_fighting");
    }

    [Fact]
    public async Task A_player_who_does_nothing_loses_and_the_pokemon_is_free_again()
    {
        var clock = new ShiftedClock();
        await using var host = factory.WithServices(services => services.AddSingleton<TimeProvider>(clock));
        using var ash = await host.CreatePlayerAsync();
        using var misty = await host.CreatePlayerAsync();
        await host.MeetAsync(ash, misty);
        await host.GoOnlineAsync(ash, misty);
        var (pikachu, onix) = (await host.CatchAsync(ash, 25), await host.CatchAsync(misty, 95));
        await host.CatchAsync(misty, 120);
        var battle = await Started(ash, [pikachu], misty, [onix]);
        await (await Choose(ash, battle, 1, "Quick")).ShouldBe(HttpStatusCode.NoContent);

        clock.Offset = TimeSpan.FromMinutes(1);

        var end = await TestHost.EventuallyAsync(() => Read(ash, battle), one => one.GetProperty("state").GetString() == "Finished");
        end.GetProperty("winner").GetString().ShouldBe(ash.TrainerName);
        await (await misty.Client.DeleteAsync($"/api/pokemon/{onix}", Ct)).ShouldBe(HttpStatusCode.NoContent);
        var unanswered = await Challenged(ash, misty, pikachu);
        clock.Offset = TimeSpan.FromMinutes(10);
        await TestHost.EventuallyAsync(() => Read(ash, unanswered), one => one.GetProperty("state").GetString() == "Expired");
    }

    [Fact]
    public async Task A_battle_belongs_to_its_two_players_and_shows_no_secret()
    {
        using var ash = await factory.CreatePlayerAsync();
        using var misty = await factory.CreatePlayerAsync();
        using var stranger = await factory.CreatePlayerAsync();
        await factory.MeetAsync(ash, misty);
        await factory.GoOnlineAsync(ash, misty);
        var (pikachu, onix) = (await factory.CatchAsync(ash, 25), await factory.CatchAsync(misty, 95));
        await (await Challenge(ash, misty, onix)).ShouldBe(HttpStatusCode.NotFound);
        var battle = await Started(ash, [pikachu], misty, [onix]);

        await (await stranger.Client.GetAsync($"/api/battles/{battle}", Ct)).ShouldBe(HttpStatusCode.NotFound);
        await (await Choose(stranger, battle, 1, "Quick")).ShouldBe(HttpStatusCode.NotFound);
        await (await misty.Client.PostAsJsonAsync($"/api/battles/{battle}/actions", new { turn = 1, action = 99 }, Ct)).ShouldBe(HttpStatusCode.BadRequest);
        await (await Choose(misty, battle, 1, "Secondary")).ShouldBe(HttpStatusCode.NoContent);

        var seen = await Read(ash, battle);
        seen.GetProperty("opponent").GetProperty("ready").GetBoolean().ShouldBeTrue();
        seen.GetRawText().ShouldNotContain("Secondary");
    }
}
