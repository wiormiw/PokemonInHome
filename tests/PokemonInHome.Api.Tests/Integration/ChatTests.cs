using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using PokemonInHome.Domain.Chats;

namespace PokemonInHome.Api.Tests.Integration;

public sealed class ChatTests(ApiFactory factory)
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private static string With(TestPlayer friend) => $"/api/friends/{friend.TrainerName}/messages";

    private static string In(Guid group) => $"/api/groups/{group}/messages";

    private static Task<HttpResponseMessage> Say(TestPlayer player, string chat, string? text, Guid? pokemonId = null) =>
        player.Client.PostAsJsonAsync(chat, new { text, pokemonId }, Ct);

    private static async Task<JsonElement[]> Read(TestPlayer player, string chat) =>
        [.. (await (await player.Client.GetAsync(chat, Ct)).ShouldBe(HttpStatusCode.OK)).GetProperty("items").EnumerateArray()];

    private static async Task<(string?, string?)[]> Lines(TestPlayer player, string chat) =>
        [.. (await Read(player, chat)).Select(one => (one.GetProperty("from").GetString(), one.TryGetProperty("text", out var text) ? text.GetString() : null))];

    private static async Task<JsonElement> Chats(TestPlayer player) => await (await player.Client.GetAsync("/api/chats", Ct)).ShouldBe(HttpStatusCode.OK);

    private static async Task<JsonElement> Group(TestPlayer player) => (await Chats(player)).GetProperty("groups").EnumerateArray().ShouldHaveSingleItem();

    private static string?[] Names(JsonElement group, string list) => [.. group.GetProperty(list).EnumerateArray().Select(one => one.GetString())];

    private static async Task<Guid> StartGroup(TestPlayer player, string name = "Cave explorers") =>
        (await (await player.Client.PostAsJsonAsync("/api/groups", new { name }, Ct)).ShouldBe(HttpStatusCode.Created)).GetProperty("id").GetGuid();

    private static Task<HttpResponseMessage> Invite(TestPlayer player, Guid group, TestPlayer friend) =>
        player.Client.PostAsJsonAsync($"/api/groups/{group}/invites", new { trainerName = friend.TrainerName }, Ct);

    private static Task<HttpResponseMessage> Join(TestPlayer player, Guid group) => player.Client.PostAsync($"/api/groups/{group}/join", null, Ct);

    private static Task<HttpResponseMessage> Remove(TestPlayer player, Guid group, TestPlayer member) =>
        player.Client.DeleteAsync($"/api/groups/{group}/members/{member.TrainerName}", Ct);

    private static Task<HttpResponseMessage> Block(TestPlayer player, TestPlayer other) =>
        player.Client.PostAsJsonAsync("/api/blocks", new { trainerName = other.TrainerName }, Ct);

    [Fact]
    public async Task Friends_write_to_each_other_and_show_a_pokemon_that_is_live()
    {
        await using var host = factory.OnKestrel();
        using var ash = await factory.CreatePlayerAsync();
        using var misty = await factory.CreatePlayerAsync();
        await factory.MeetAsync(ash, misty);
        await using var mistys = await HubProbe.ConnectAsync(host, misty);
        var pikachu = await factory.CatchAsync(ash, 25);

        await (await Say(ash, With(misty), "  Look <b>here</b>  ")).ShouldBe(HttpStatusCode.Created);
        await (await Say(ash, With(misty), null, pikachu)).ShouldBe(HttpStatusCode.Created);
        await (await Say(misty, With(ash), "Nice")).ShouldBe(HttpStatusCode.Created);

        await mistys.WaitFor("ChatChanged", times: 3);
        await (await ash.Client.PutAsJsonAsync($"/api/pokemon/{pikachu}/nickname", new { nickname = "Sparky" }, Ct)).ShouldBe(HttpStatusCode.NoContent);
        (await Lines(misty, With(ash))).ShouldBe([(misty.TrainerName, "Nice"), (ash.TrainerName, null), (ash.TrainerName, "Look <b>here</b>")]);
        (await Lines(ash, With(misty))).Length.ShouldBe(3);
        var shown = (await Read(misty, With(ash)))[1].GetProperty("pokemon");
        (shown.GetProperty("speciesId").GetInt32(), shown.GetProperty("nickname").GetString(), shown.GetProperty("level").GetInt32(), shown.GetProperty("isShiny").GetBoolean())
            .ShouldBe((25, "Sparky", 5, false));
        var chat = (await Chats(misty)).GetProperty("friends").EnumerateArray().ShouldHaveSingleItem();
        chat.GetProperty("trainerName").GetString().ShouldBe(ash.TrainerName);
        chat.GetProperty("lastMessageId").GetGuid().ShouldBe((await Read(misty, With(ash)))[0].GetProperty("id").GetGuid());
        // My own words from another device are not new for me.
        chat.GetProperty("isLastMine").GetBoolean().ShouldBeTrue();
        (await Chats(ash)).GetProperty("friends")[0].GetProperty("isLastMine").GetBoolean().ShouldBeFalse();
    }

    [Fact]
    public async Task Strangers_cannot_write_or_read()
    {
        using var ash = await factory.CreatePlayerAsync();
        using var misty = await factory.CreatePlayerAsync();
        var group = await StartGroup(ash);

        (await (await Say(ash, With(misty), "Hello")).ShouldBe(HttpStatusCode.Conflict)).Code().ShouldBe("friend.needed");
        (await (await misty.Client.GetAsync(With(ash), Ct)).ShouldBe(HttpStatusCode.Conflict)).Code().ShouldBe("friend.needed");
        (await (await Say(ash, With(ash), "Hello me")).ShouldBe(HttpStatusCode.Conflict)).Code().ShouldBe("friend.needed");
        (await (await Say(misty, In(group), "Hello")).ShouldBe(HttpStatusCode.NotFound)).Code().ShouldBe("chat.group_not_found");
        (await (await misty.Client.GetAsync(In(group), Ct)).ShouldBe(HttpStatusCode.NotFound)).Code().ShouldBe("chat.group_not_found");
        (await (await Join(misty, group)).ShouldBe(HttpStatusCode.NotFound)).Code().ShouldBe("chat.group_not_found");
        (await (await Remove(misty, group, ash)).ShouldBe(HttpStatusCode.NotFound)).Code().ShouldBe("chat.group_not_found");
        (await (await Invite(ash, group, misty)).ShouldBe(HttpStatusCode.Conflict)).Code().ShouldBe("friend.needed");
    }

    [Theory]
    [InlineData(null)]
    [InlineData("   ")]
    [InlineData("two\nlines")]
    [InlineData("301")]
    public async Task A_message_needs_a_short_text_on_one_line(string? text)
    {
        using var ash = await factory.CreatePlayerAsync();
        var group = await StartGroup(ash);

        await (await Say(ash, In(group), text == "301" ? new string('a', 301) : text)).ShouldBe(HttpStatusCode.BadRequest);
        await (await Say(ash, In(group), new string('a', 300))).ShouldBe(HttpStatusCode.Created);
    }

    [Fact]
    public async Task Nobody_shows_a_pokemon_of_somebody_else()
    {
        using var ash = await factory.CreatePlayerAsync();
        using var misty = await factory.CreatePlayerAsync();
        await factory.MeetAsync(ash, misty);
        var staryu = await factory.CatchAsync(misty, 120);

        (await (await Say(ash, With(misty), "Mine", staryu)).ShouldBe(HttpStatusCode.NotFound)).Code().ShouldBe("pokemon.not_found");
    }

    [Fact]
    public async Task The_21st_message_in_a_minute_is_refused()
    {
        var clock = new ShiftedClock();
        await using var host = factory.WithServices(services => services.AddSingleton<TimeProvider>(clock));
        using var ash = await host.CreatePlayerAsync();
        var group = await StartGroup(ash);
        for (var i = 0; i < 20; i++) await (await Say(ash, In(group), $"{i}")).ShouldBe(HttpStatusCode.Created);

        (await (await Say(ash, In(group), "again")).ShouldBe(HttpStatusCode.Conflict)).Code().ShouldBe("chat.too_fast");

        clock.Offset = TimeSpan.FromMinutes(1);
        await (await Say(ash, In(group), "again")).ShouldBe(HttpStatusCode.Created);
        clock.Offset = TimeSpan.FromDays(31);
        await (await ash.Client.PostAsJsonAsync("/api/auth/login", new { ash.Email, TestPlayer.Password }, Ct)).ShouldBe(HttpStatusCode.OK);
        (await Read(ash, In(group))).ShouldBeEmpty("a chat shows 30 days");
    }

    [Fact]
    public async Task A_group_grows_with_friends_who_say_yes()
    {
        using var ash = await factory.CreatePlayerAsync();
        using var misty = await factory.CreatePlayerAsync();
        using var brock = await factory.CreatePlayerAsync();
        await factory.MeetAsync(ash, misty);
        await factory.MeetAsync(misty, brock);
        var group = await StartGroup(ash);
        await (await Invite(ash, group, misty)).ShouldBe(HttpStatusCode.NoContent);

        var invited = await Group(misty);
        (invited.GetProperty("name").GetString(), invited.GetProperty("isInvite").GetBoolean()).ShouldBe(("Cave explorers", true));
        (await (await misty.Client.GetAsync(In(group), Ct)).ShouldBe(HttpStatusCode.NotFound)).Code().ShouldBe("chat.group_not_found");
        (await (await Invite(ash, group, misty)).ShouldBe(HttpStatusCode.Conflict)).Code().ShouldBe("chat.already_in_group");

        await (await Join(misty, group)).ShouldBe(HttpStatusCode.NoContent);
        await (await Invite(misty, group, brock)).ShouldBe(HttpStatusCode.NoContent);
        await (await Join(brock, group)).ShouldBe(HttpStatusCode.NoContent);
        await (await Say(brock, In(group), "Hi all")).ShouldBe(HttpStatusCode.Created);

        (await Lines(ash, In(group))).ShouldBe([(brock.TrainerName, "Hi all")]);
        Names(await Group(ash), "members").ShouldBe([ash.TrainerName, misty.TrainerName, brock.TrainerName]);
        (await Chats(misty)).GetProperty("friends").GetArrayLength().ShouldBe(0);

        (await (await Remove(misty, group, brock)).ShouldBe(HttpStatusCode.Conflict)).Code().ShouldBe("chat.not_first");
        await (await Remove(ash, group, brock)).ShouldBe(HttpStatusCode.NoContent);
        await (await Say(brock, In(group), "Hello?")).ShouldBe(HttpStatusCode.NotFound);
        await (await Remove(ash, group, ash)).ShouldBe(HttpStatusCode.NoContent);
        await (await Invite(misty, group, brock)).ShouldBe(HttpStatusCode.NoContent);
        await (await Remove(brock, group, brock)).ShouldBe(HttpStatusCode.NoContent);
        Names(await Group(misty), "invited").ShouldBeEmpty();
        await (await Remove(misty, group, misty)).ShouldBe(HttpStatusCode.NoContent);
        (await factory.QueryAsync(db => db.Set<ChatGroup>().CountAsync(one => one.Id == new ChatGroupId(group), Ct))).ShouldBe(0, "nobody is left");
        (await factory.QueryAsync(db => db.Set<ChatMessage>().CountAsync(one => one.GroupId == new ChatGroupId(group), Ct))).ShouldBe(0);
    }

    [Fact]
    public async Task A_blocked_trainer_is_gone_and_cannot_ask_again()
    {
        using var ash = await factory.CreatePlayerAsync();
        using var misty = await factory.CreatePlayerAsync();
        await factory.MeetAsync(ash, misty);
        var group = await StartGroup(ash);
        await (await Invite(ash, group, misty)).ShouldBe(HttpStatusCode.NoContent);
        await (await Join(misty, group)).ShouldBe(HttpStatusCode.NoContent);
        await (await Say(misty, In(group), "Rude")).ShouldBe(HttpStatusCode.Created);
        Task<HttpResponseMessage> Ask(TestPlayer from, TestPlayer to) => from.Client.PostAsJsonAsync("/api/friends", new { trainerName = to.TrainerName }, Ct);

        await (await Block(ash, misty)).ShouldBe(HttpStatusCode.NoContent);
        await (await Block(ash, misty)).ShouldBe(HttpStatusCode.NoContent);

        (await (await Say(misty, With(ash), "Hey")).ShouldBe(HttpStatusCode.Conflict)).Code().ShouldBe("friend.needed");
        (await Lines(ash, In(group))).ShouldBeEmpty();
        (await Lines(misty, In(group))).ShouldHaveSingleItem();
        (await Group(misty)).GetProperty("isLastMine").GetBoolean().ShouldBeTrue();
        (await Group(ash)).TryGetProperty("lastMessageId", out _).ShouldBeFalse();
        (await (await Ask(misty, ash)).ShouldBe(HttpStatusCode.NotFound)).Code().ShouldBe("player.not_found");
        (await (await Ask(ash, misty)).ShouldBe(HttpStatusCode.Conflict)).Code().ShouldBe("friend.blocked");
        (await (await ash.Client.GetAsync("/api/blocks", Ct)).ShouldBe(HttpStatusCode.OK)).EnumerateArray().Select(one => one.GetString()).ShouldBe([misty.TrainerName]);
        await (await Block(ash, ash)).ShouldBe(HttpStatusCode.BadRequest);

        await (await ash.Client.DeleteAsync($"/api/blocks/{misty.TrainerName}", Ct)).ShouldBe(HttpStatusCode.NoContent);
        (await Lines(ash, In(group))).ShouldHaveSingleItem();
        await (await Ask(misty, ash)).ShouldBe(HttpStatusCode.NoContent);
    }

    [Fact]
    public async Task A_reported_message_stays_when_everybody_left_the_group()
    {
        using var ash = await factory.CreatePlayerAsync();
        using var misty = await factory.CreatePlayerAsync();
        await factory.MeetAsync(ash, misty);
        var group = await StartGroup(ash);
        await (await Invite(ash, group, misty)).ShouldBe(HttpStatusCode.NoContent);
        await (await Join(misty, group)).ShouldBe(HttpStatusCode.NoContent);
        var id = (await (await Say(ash, In(group), "Bad words")).ShouldBe(HttpStatusCode.Created)).GetProperty("id").GetGuid();
        await (await misty.Client.PostAsync($"/api/messages/{id}/report", null, Ct)).ShouldBe(HttpStatusCode.NoContent);

        await (await Remove(ash, group, misty)).ShouldBe(HttpStatusCode.NoContent);
        await (await Remove(ash, group, ash)).ShouldBe(HttpStatusCode.NoContent);

        (await factory.QueryAsync(db => db.Set<MessageReport>().CountAsync(one => one.MessageId == new ChatMessageId(id), Ct))).ShouldBe(1);
        (await Chats(ash)).GetProperty("groups").GetArrayLength().ShouldBe(0);
    }

    [Fact]
    public async Task Only_who_can_read_a_message_reports_it()
    {
        using var ash = await factory.CreatePlayerAsync();
        using var misty = await factory.CreatePlayerAsync();
        using var stranger = await factory.CreatePlayerAsync();
        await factory.MeetAsync(ash, misty);
        var id = (await (await Say(ash, With(misty), "Bad words")).ShouldBe(HttpStatusCode.Created)).GetProperty("id").GetGuid();
        Task<HttpResponseMessage> Report(TestPlayer player) => player.Client.PostAsync($"/api/messages/{id}/report", null, Ct);

        foreach (var player in new[] { ash, stranger })
            (await (await Report(player)).ShouldBe(HttpStatusCode.NotFound)).Code().ShouldBe("chat.message_not_found");
        // The block ends the friendship, and a report still works after it.
        await (await Block(misty, ash)).ShouldBe(HttpStatusCode.NoContent);
        await (await Report(misty)).ShouldBe(HttpStatusCode.NoContent);
        await (await Report(misty)).ShouldBe(HttpStatusCode.NoContent);

        (await factory.QueryAsync(db => db.Set<MessageReport>().CountAsync(one => one.MessageId == new ChatMessageId(id), Ct))).ShouldBe(1);
    }
}
