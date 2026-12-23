using System.Text.Json;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;
using Microsoft.Extensions.DependencyInjection;
using PokemonInHome.Mobile;

namespace PokemonInHome.Api.Tests.Integration;

/// <summary>The client of the phone app against the real server, so a field with another name fails here and not on a phone.</summary>
public sealed class AppTests(ApiFactory factory)
{
    private sealed class Store : ISessionStore
    {
        private Session? _session;

        public Task<Session?> ReadAsync() => Task.FromResult(_session);

        public Task WriteAsync(Session? session)
        {
            _session = session;
            return Task.CompletedTask;
        }
    }

    private static async Task<ApiClient> PhoneAsync(string server, TestPlayer player)
    {
        var api = new ApiClient(new HttpClient(), new Store());
        await api.SignInAsync(server, player.Email, TestPlayer.Password);
        return api;
    }

    [Fact]
    public async Task Two_phones_catch_talk_trade_and_battle()
    {
        await using var host = factory.OnKestrel();
        using var ash = await factory.CreatePlayerAsync();
        using var misty = await factory.CreatePlayerAsync();
        var server = host.Services.GetRequiredService<IServer>().Features.Get<IServerAddressesFeature>()!.Addresses.First();
        using var mine = await PhoneAsync(server, ash);
        using var hers = await PhoneAsync(server, misty);
        await using var news = new GameNews(hers);
        var heard = new System.Collections.Concurrent.ConcurrentQueue<string>();
        news.Heard += (what, _) => heard.Enqueue(what);
        await news.StartAsync(server);
        await using var mineNews = new GameNews(mine);
        await mineNews.StartAsync(server);
        Task Hears(string name) => TestHost.EventuallyAsync(() => Task.FromResult(heard.Contains(name)), isThere => isThere);

        // First, because the server wants 3 seconds between two encounters. LookAsync waits for that by itself.
        var give = await host.CatchAsync(ash, 25);
        var get = await host.CatchAsync(misty, 120);

        (await mine.GetAsync<Passport>("/passport")).TrainerName.ShouldBe(ash.TrainerName);
        (await mine.GetAsync<List<Species>>("/species")).Count.ShouldBeGreaterThan(380);
        var wild = new PokemonInHome.Mobile.Encounters(mine) { };
        var met = await wild.LookAsync("Meadow");
        (await wild.ActiveAsync())!.Id.ShouldBe(met.Id);
        (await wild.ThrowAsync(met)).Outcome.ShouldBeOneOf("Caught", "Missed", "Fled");

        await mine.PostAsync("/friends", new TrainerRequest(misty.TrainerName));
        await Hears("FriendsChanged");
        (await hers.GetAsync<List<Friend>>("/friends")).Single().State.ShouldBe("AskedYou");
        await hers.PostAsync("/friends", new TrainerRequest(ash.TrainerName));

        var path = $"/friends/{misty.TrainerName}/messages";
        await Chats.SayAsync(mine, path, ash.TrainerName, new MessageRequest("Hi"), []);
        await Hears("ChatChanged");
        (await mine.GetAsync<Page<Message>>($"{path}?page=1&pageSize={Chats.PageSize}")).Items.Single().Text.ShouldBe("Hi");

        var group = await mine.PostAsync<Created>("/groups", new GroupRequest("Kanto club"));
        await mine.PostAsync($"/groups/{group.Id}/invites", new TrainerRequest(misty.TrainerName));
        (await hers.GetAsync<GroupList>("/chats")).Groups.Single().IsInvite.ShouldBeTrue();
        await hers.PostAsync($"/groups/{group.Id}/join");
        await Chats.SayAsync(mine, $"/groups/{group.Id}/messages", ash.TrainerName, new MessageRequest(null, give), []);
        (await hers.GetAsync<Page<Message>>($"/groups/{group.Id}/messages?page=1&pageSize={Chats.PageSize}")).Items.Single().Pokemon!.Id.ShouldBe(give);

        (await mine.GetAsync<Page<Owned>>($"/players/{misty.TrainerName}/pokemon?page=1&pageSize=30&search=STARYU")).TotalCount.ShouldBe(1);
        var card = await mine.PostAsync<CardCode>($"/pokemon/{give}/card");
        (await mine.GetAsync<JsonElement>($"/cards/{card.Code}")).GetProperty("speciesId").GetInt32().ShouldBe(25);

        await mine.PostAsync("/trades", new TradeRequest(give, get));
        await Hears("TradeOffered");
        var offer = (await hers.GetAsync<Trades>("/trades")).Open.Single();
        (offer.Offered.SpeciesId, offer.Requested.SpeciesId).ShouldBe((25, 120));
        await hers.PostAsync($"/trades/{offer.Id}/accept");
        (await mine.GetAsync<Trades>("/trades")).Closed.Single().State.ShouldBe("Accepted");
        (await mine.GetAsync<Page<Owned>>("/pokemon?pageSize=50")).Items.ShouldContain(one => one.Id == get && one.OriginalTrainer == misty.TrainerName);
        // Pikachu lives with Misty now, but it stays in the Pokédex.
        (await mine.GetAsync<Pokedex>("/pokedex")).Entries.Single(one => one.SpeciesId == 25).CaughtAt.ShouldNotBeNull();

        await mine.PostAsync("/battles", new ChallengeRequest(misty.TrainerName, [get]));
        await Hears("BattleChallenged");
        var id = (await hers.GetAsync<BattleRecord>("/battles")).Open.Single().Id;
        await hers.PostAsync($"/battles/{id}/accept", new TeamRequest([give]));
        var before = await mine.GetAsync<Battle>($"/battles/{id}");
        await mine.PostAsync($"/battles/{id}/actions", new ActionRequest(before.Turn, BattleRules.MovesOf(before.Challenger)[0]));
        // Each phone only knows its own moves.
        var herView = await hers.GetAsync<Battle>($"/battles/{id}");
        BattleRules.MovesOf(before.Opponent).ShouldBeEmpty();
        await hers.PostAsync($"/battles/{id}/actions", new ActionRequest(before.Turn, BattleRules.MovesOf(herView.Opponent)[0]));
        var after = await TestHost.EventuallyAsync(() => mine.GetAsync<Battle>($"/battles/{id}"), battle => BattleRules.HasNewTurn(before, battle));
        after.LastTurn.ShouldNotBeEmpty();
        // The app plays the turn step by step, and must end where the server is.
        var played = after.LastTurn.Aggregate(before, BattleRules.Apply);
        played.Challenger.Team[0].Hp.ShouldBe(after.Challenger.Team[0].Hp);
        played.Opponent.Team[0].Hp.ShouldBe(after.Opponent.Team[0].Hp);

        await hers.PostAsync($"/battles/{id}/forfeit");
        var finished = (await mine.GetAsync<BattleRecord>("/battles")).Finished.Single();
        finished.Winner.ShouldBe(ash.TrainerName);
        finished.OpponentTeam.Single().SpeciesId.ShouldBe(25);

        await mine.PostAsync("/blocks", new TrainerRequest(misty.TrainerName));
        (await mine.GetAsync<List<string>>("/blocks")).ShouldBe([misty.TrainerName]);
        await mine.DeleteAsync($"/blocks/{misty.TrainerName}");

        await mine.PostAsync("/auth/account/delete", new DeleteAccountRequest(TestPlayer.Password));
        (await Should.ThrowAsync<ApiException>(() => mine.SignInAsync(server, ash.Email, TestPlayer.Password))).Status.ShouldBe(401);
    }
}
