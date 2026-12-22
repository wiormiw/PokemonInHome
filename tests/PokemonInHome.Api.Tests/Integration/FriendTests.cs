using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using PokemonInHome.Domain.Players;
using PokemonInHome.Infrastructure.Realtime;

namespace PokemonInHome.Api.Tests.Integration;

public sealed class FriendTests(ApiFactory factory)
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private static Task<HttpResponseMessage> Ask(TestPlayer player, string trainerName) =>
        player.Client.PostAsJsonAsync("/api/friends", new { trainerName }, Ct);

    private static async Task<JsonElement[]> Friends(TestPlayer player) =>
        [.. (await (await player.Client.GetAsync("/api/friends", Ct)).ShouldBe(HttpStatusCode.OK)).EnumerateArray()];

    private static async Task<(string?, string?)[]> States(TestPlayer player) =>
        [.. (await Friends(player)).Select(one => (one.GetProperty("trainerName").GetString(), one.GetProperty("state").GetString()))];

    private static async Task<bool> SeesOnline(TestPlayer player) => (await Friends(player)).Single().GetProperty("isOnline").GetBoolean();

    private static Task<HttpResponseMessage> Challenge(TestPlayer player, TestPlayer opponent, Guid pokemon) =>
        player.Client.PostAsJsonAsync("/api/battles", new { opponent = opponent.TrainerName, pokemonIds = new[] { pokemon } }, Ct);

    [Fact]
    public async Task Two_trainers_know_each_other_when_both_asked()
    {
        await using var host = factory.OnKestrel();
        using var ash = await factory.CreatePlayerAsync();
        using var misty = await factory.CreatePlayerAsync();
        await using var mistys = await HubProbe.ConnectAsync(host, misty);

        await (await Ask(ash, misty.TrainerName.ToUpperInvariant())).ShouldBe(HttpStatusCode.NoContent);

        await mistys.WaitFor("FriendsChanged");
        (await States(ash)).ShouldBe([(misty.TrainerName, "Asked")]);
        (await States(misty)).ShouldBe([(ash.TrainerName, "AskedYou")]);
        (await SeesOnline(ash)).ShouldBeFalse("only a friend sees who is online");
        (await (await Ask(ash, misty.TrainerName)).ShouldBe(HttpStatusCode.Conflict)).Code().ShouldBe("friend.already_asked");

        await (await Ask(misty, ash.TrainerName)).ShouldBe(HttpStatusCode.NoContent);

        (await States(ash)).ShouldBe([(misty.TrainerName, "Friend")]);
        (await States(misty)).ShouldBe([(ash.TrainerName, "Friend")]);
        (await (await Ask(misty, ash.TrainerName)).ShouldBe(HttpStatusCode.Conflict)).Code().ShouldBe("friend.already_friends");
    }

    [Fact]
    public async Task Both_can_say_no_or_stop()
    {
        using var ash = await factory.CreatePlayerAsync();
        using var misty = await factory.CreatePlayerAsync();
        await (await Ask(ash, misty.TrainerName)).ShouldBe(HttpStatusCode.NoContent);

        await (await misty.Client.DeleteAsync($"/api/friends/{ash.TrainerName}", Ct)).ShouldBe(HttpStatusCode.NoContent);

        (await States(ash)).ShouldBeEmpty();
        (await (await ash.Client.DeleteAsync($"/api/friends/{misty.TrainerName}", Ct)).ShouldBe(HttpStatusCode.NotFound)).Code().ShouldBe("friend.not_found");
    }

    [Fact]
    public async Task A_trainer_cannot_ask_nobody_or_themself()
    {
        using var ash = await factory.CreatePlayerAsync();

        (await (await Ask(ash, "Nobody-here")).ShouldBe(HttpStatusCode.NotFound)).Code().ShouldBe("player.not_found");
        await (await Ask(ash, ash.TrainerName)).ShouldBe(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task A_trainer_can_be_asked_by_the_number_in_the_passport()
    {
        using var ash = await factory.CreatePlayerAsync();
        using var misty = await factory.CreatePlayerAsync();
        var number = (await (await misty.Client.GetAsync("/api/passport", Ct)).ShouldBe(HttpStatusCode.OK)).GetProperty("trainerId").GetRawText();
        // Somebody takes the number of Misty as a name, to get the questions for Misty.
        using var liar = await factory.CreatePlayerAsync(number);

        await (await Ask(ash, $" {number[..4]} {number[4..]} ")).ShouldBe(HttpStatusCode.NoContent);

        (await States(ash)).ShouldBe([(misty.TrainerName, "Asked")]);
        (await (await Ask(ash, "10000000")).ShouldBe(HttpStatusCode.NotFound)).Code().ShouldBe("player.not_found");
    }

    [Fact]
    public async Task Two_simultaneous_questions_make_one_friendship()
    {
        using var ash = await factory.CreatePlayerAsync();
        using var misty = await factory.CreatePlayerAsync();

        var responses = await Task.WhenAll(Ask(ash, misty.TrainerName), Ask(misty, ash.TrainerName));

        responses.ShouldContain(response => response.StatusCode == HttpStatusCode.NoContent);
        (await States(ash)).Length.ShouldBe(1);
    }

    [Fact]
    public async Task A_trainer_has_at_most_100_friends_and_questions()
    {
        using var ash = await factory.CreatePlayerAsync();
        using var misty = await factory.CreatePlayerAsync();
        await factory.QueryAsync(async db =>
        {
            for (var i = 0; i < 100; i++)
            {
                var other = Player.Register(PlayerId.New(), (TrainerName)TrainerName.Create(ApiFactory.NewTrainerName()).Value!, Domain.Species.Region.Kanto);
                db.AddRange(new Infrastructure.Identity.AppUser { Id = other.Id.Value }, other, (Friendship)Friendship.Ask(new PlayerId(ash.Id), other.Id).Value!);
            }
            return await db.SaveChangesAsync(Ct);
        });

        (await (await Ask(ash, misty.TrainerName)).ShouldBe(HttpStatusCode.Conflict)).Code().ShouldBe("friend.too_many");
    }

    [Fact]
    public async Task Strangers_cannot_trade_gift_or_fight()
    {
        using var ash = await factory.CreatePlayerAsync();
        using var misty = await factory.CreatePlayerAsync();
        var (pikachu, pidgey, staryu) = (await factory.CatchAsync(ash, 25), await factory.CatchAsync(ash, 16), await factory.CatchAsync(misty, 120));
        await factory.GoOnlineAsync(misty);
        // A question alone is not a friendship.
        await (await Ask(ash, misty.TrainerName)).ShouldBe(HttpStatusCode.NoContent);

        foreach (var refused in new[]
        {
            await ash.Client.PostAsJsonAsync("/api/trades", new { offeredPokemonId = pikachu, requestedPokemonId = staryu }, Ct),
            await ash.Client.PostAsJsonAsync($"/api/pokemon/{pidgey}/gift", new { trainerName = misty.TrainerName }, Ct),
            await Challenge(ash, misty, pikachu),
        })
            (await refused.ShouldBe(HttpStatusCode.Conflict)).Code().ShouldBe("friend.needed");
    }

    [Fact]
    public async Task Only_a_friend_who_is_online_can_be_challenged()
    {
        await using var host = factory.OnKestrel();
        using var ash = await factory.CreatePlayerAsync();
        using var misty = await factory.CreatePlayerAsync();
        await factory.MeetAsync(ash, misty);
        var pikachu = await factory.CatchAsync(ash, 25);
        (await SeesOnline(ash)).ShouldBeFalse();
        (await (await Challenge(ash, misty, pikachu)).ShouldBe(HttpStatusCode.Conflict)).Code().ShouldBe("battle.opponent_offline");

        await using (await HubProbe.ConnectAsync(host, misty))
        {
            var second = await HubProbe.ConnectAsync(host, misty);
            await TestHost.EventuallyAsync(() => SeesOnline(ash), online => online);
            await second.DisposeAsync();
            await Task.Delay(200, Ct);
            (await SeesOnline(ash)).ShouldBeTrue("the other device is still connected");
            await (await Challenge(ash, misty, pikachu)).ShouldBe(HttpStatusCode.Created);
        }

        await TestHost.EventuallyAsync(() => SeesOnline(ash), online => !online);
    }

    [Fact]
    public async Task A_connection_of_a_crashed_server_ends_and_a_live_one_stays()
    {
        var clock = new ShiftedClock();
        await using var host = factory.WithServices(services => services.AddSingleton<TimeProvider>(clock));
        using var ash = await host.CreatePlayerAsync();
        using var misty = await host.CreatePlayerAsync();
        await host.MeetAsync(ash, misty);
        // Not known to the presence of this server, so nobody refreshes it.
        await host.QueryAsync(async db =>
        {
            db.Add(new PlayerConnection("lost", new PlayerId(misty.Id), DateTimeOffset.UtcNow));
            return await db.SaveChangesAsync(Ct);
        });
        var presence = host.Services.GetRequiredService<Presence>();
        await presence.ConnectedAsync("live", new PlayerId(ash.Id), Ct);
        (await SeesOnline(ash)).ShouldBeTrue();

        clock.Offset = TimeSpan.FromMinutes(2);
        (await SeesOnline(ash)).ShouldBeFalse();
        await presence.RefreshAsync(Ct);

        (await SeesOnline(misty)).ShouldBeTrue();
        (await host.QueryAsync(db => db.Set<PlayerConnection>().Select(one => one.Id).ToListAsync(Ct))).ShouldBe(["live"]);
    }
}
