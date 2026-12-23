using System.Text.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;

namespace PokemonInHome.Api.Tests.Integration;

/// <summary>What the people who run the game can do, with their own accounts. The first admin comes from the settings.</summary>
public sealed class StaffTests(ApiFactory factory)
{
    private const string Password = "staff password 1";

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private static async Task<HttpClient> SignIn(WebApplicationFactory<Program> host, string email, string password)
    {
        var client = host.CreateClient(ApiFactory.HttpsClient);
        await (await client.PostAsJsonAsync("/api/auth/login", new { email, password }, Ct)).ShouldBe(HttpStatusCode.OK);
        return client;
    }

    private static Task<HttpClient> Admin(WebApplicationFactory<Program> host) => SignIn(host, ApiFactory.AdminEmail, ApiFactory.AdminPassword);

    private static async Task<(HttpClient Client, Guid Id, string Email)> Moderator(WebApplicationFactory<Program> host)
    {
        using var admin = await Admin(host);
        var email = $"{Guid.NewGuid():N}@staff.example.com";
        var made = await admin.PostAsJsonAsync("/api/admin/staff", new { email, password = Password, role = "Moderator" }, Ct);
        return (await SignIn(host, email, Password), (await made.ShouldBe(HttpStatusCode.Created)).GetProperty("id").GetGuid(), email);
    }

    private static Task<HttpResponseMessage> Suspend(HttpClient staff, TestPlayer player, int? days, string reason = "Rude words") =>
        staff.PostAsJsonAsync($"/api/admin/players/{player.Id}/suspension", new { days, reason }, Ct);

    private static Task<HttpResponseMessage> Login(HttpClient client, TestPlayer player, string password = TestPlayer.Password) =>
        client.PostAsJsonAsync("/api/auth/login", new { player.Email, password }, Ct);

    private static async Task<Guid> Said(TestPlayer from, TestPlayer to, string text) =>
        (await (await from.Client.PostAsJsonAsync($"/api/friends/{to.TrainerName}/messages", new { text }, Ct)).ShouldBe(HttpStatusCode.Created)).GetProperty("id").GetGuid();

    private static async Task<JsonElement?> Report(HttpClient staff, Guid message)
    {
        var all = await (await staff.GetAsync("/api/admin/reports", Ct)).ShouldBe(HttpStatusCode.OK);
        return all.EnumerateArray().Where(one => one.GetProperty("messageId").GetGuid() == message).Select(one => (JsonElement?)one).SingleOrDefault();
    }

    [Fact]
    public async Task Players_have_no_way_to_the_staff_and_the_staff_does_not_play()
    {
        using var player = await factory.CreatePlayerAsync();
        using var visitor = factory.CreateApiClient();
        using var admin = await Admin(factory);
        foreach (var path in (string[])["me", "overview", "reports", "players", "staff"])
        {
            (await visitor.GetAsync($"/api/admin/{path}", Ct)).StatusCode.ShouldBe(HttpStatusCode.Unauthorized, path);
            (await player.Client.GetAsync($"/api/admin/{path}", Ct)).StatusCode.ShouldBe(HttpStatusCode.Forbidden, path);
            (await admin.GetAsync($"/api/admin/{path}", Ct)).StatusCode.ShouldBe(HttpStatusCode.OK, path);
        }
        (await Suspend(player.Client, player, 1)).StatusCode.ShouldBe(HttpStatusCode.Forbidden);

        (await admin.GetAsync("/api/passport", Ct)).StatusCode.ShouldBe(HttpStatusCode.Forbidden);
        (await admin.PostAsJsonAsync("/api/encounters", new { place = "Meadow" }, Ct)).StatusCode.ShouldBe(HttpStatusCode.Forbidden);
        (await admin.PostAsync("/hubs/game/negotiate?negotiateVersion=1", null, Ct)).StatusCode.ShouldBe(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task A_moderator_has_fewer_permissions_than_an_admin()
    {
        using var player = await factory.CreatePlayerAsync();
        var (moderator, _, email) = await Moderator(factory);
        using var closing = moderator;

        var me = await (await moderator.GetAsync("/api/admin/me", Ct)).ShouldBe(HttpStatusCode.OK);
        (me.GetProperty("email").GetString(), me.GetProperty("role").GetString()).ShouldBe((email, "Moderator"));
        me.GetProperty("permissions").EnumerateArray().Select(one => one.GetString()).ShouldBe(["HandleReports", "SuspendPlayers"], ignoreOrder: true);

        (await moderator.GetAsync("/api/admin/staff", Ct)).StatusCode.ShouldBe(HttpStatusCode.Forbidden);
        (await moderator.PostAsJsonAsync("/api/admin/staff", new { email = "x@example.com", password = Password, role = "Admin" }, Ct)).StatusCode.ShouldBe(HttpStatusCode.Forbidden);
        (await moderator.DeleteAsync($"/api/admin/players/{player.Id}", Ct)).StatusCode.ShouldBe(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task Only_an_admin_sees_emails_and_finds_players_with_them()
    {
        using var player = await factory.CreatePlayerAsync();
        var (moderator, _, _) = await Moderator(factory);
        using var closing = moderator;
        using var admin = await Admin(factory);

        static async Task<JsonElement[]> Find(HttpClient staff, string search) =>
            [.. (await (await staff.GetAsync($"/api/admin/players?search={Uri.EscapeDataString(search)}", Ct)).ShouldBe(HttpStatusCode.OK)).EnumerateArray()];

        (await Find(admin, player.Email)).ShouldHaveSingleItem().GetProperty("email").GetString().ShouldBe(player.Email);
        (await Find(moderator, player.Email)).ShouldBeEmpty();
        var found = (await Find(moderator, player.TrainerName.ToLowerInvariant())).ShouldHaveSingleItem();
        found.GetProperty("id").GetGuid().ShouldBe(player.Id);
        found.TryGetProperty("email", out var _).ShouldBeFalse();
        (await Find(moderator, $"{found.GetProperty("trainerId").GetInt32()}")).ShouldHaveSingleItem();
        // Not a pattern: % and _ are plain letters.
        (await Find(admin, "%")).ShouldBeEmpty();
    }

    [Fact]
    public async Task A_report_waits_until_somebody_closes_it()
    {
        using var ash = await factory.CreatePlayerAsync();
        using var misty = await factory.CreatePlayerAsync();
        await factory.MeetAsync(ash, misty);
        var (moderator, _, _) = await Moderator(factory);
        using var closing = moderator;
        await (await ash.Client.PutAsJsonAsync("/api/passport/look", new { body = 0, skin = 0, eyes = 0, hair = 4, hairColor = 0, hat = 0, shirt = 0, shirtColor = 0, pants = 0, pantsColor = 0, shoes = 0 }, Ct)).ShouldBe(HttpStatusCode.NoContent);
        var message = await Said(ash, misty, "Something rude");
        (await Report(moderator, message)).ShouldBeNull();

        await (await misty.Client.PostAsync($"/api/messages/{message}/report", null, Ct)).ShouldBe(HttpStatusCode.NoContent);
        var report = (await Report(moderator, message)).ShouldNotBeNull();
        (report.GetProperty("text").GetString(), report.GetProperty("trainerName").GetString()).ShouldBe(("Something rude", ash.TrainerName));
        report.GetProperty("playerId").GetGuid().ShouldBe(ash.Id);
        // The face next to the words, and next to the name in the list.
        var row = (await (await moderator.GetAsync($"/api/admin/players?search={ash.TrainerName}", Ct)).ShouldBe(HttpStatusCode.OK)).EnumerateArray().ShouldHaveSingleItem();
        report.GetProperty("trainerId").GetInt32().ShouldBe(row.GetProperty("trainerId").GetInt32());
        foreach (var one in (JsonElement[])[report, row]) one.GetProperty("look").GetProperty("hair").GetInt32().ShouldBe(4);
        report.GetProperty("reporters").EnumerateArray().Select(one => one.GetString()).ShouldBe([misty.TrainerName]);

        await (await moderator.PostAsync($"/api/admin/reports/{message}/close", null, Ct)).ShouldBe(HttpStatusCode.NoContent);
        (await Report(moderator, message)).ShouldBeNull();
        (await moderator.PostAsync($"/api/admin/reports/{message}/close", null, Ct)).StatusCode.ShouldBe(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task A_suspended_player_is_out_with_all_their_sessions_and_reads_why()
    {
        var clock = new ShiftedClock();
        await using var host = factory.WithServices(services => services.AddSingleton<TimeProvider>(clock));
        using var player = await host.CreatePlayerAsync();
        var tokens = await (await player.Client.PostAsJsonAsync("/api/auth/login?bearer=true", new { player.Email, TestPlayer.Password }, Ct)).ShouldBe(HttpStatusCode.OK);
        var (moderator, _, _) = await Moderator(host);
        using var closing = moderator;

        await (await Suspend(moderator, player, 3)).ShouldBe(HttpStatusCode.NoContent);

        // A new password gives a fresh sign-in, so this would be the way around it.
        (await (await player.Client.PostAsJsonAsync("/api/auth/password", new { current = TestPlayer.Password, password = "a different password" }, Ct))
            .ShouldBe(HttpStatusCode.Forbidden)).Code().ShouldBe("account.suspended");
        using var visitor = host.CreateClient(ApiFactory.HttpsClient);
        (await Login(visitor, player, "not the password")).StatusCode.ShouldBe(HttpStatusCode.Unauthorized, "only the owner hears about it");
        var refused = await (await Login(visitor, player)).ShouldBe(HttpStatusCode.Forbidden);
        refused.Code().ShouldBe("account.suspended");
        refused.GetProperty("detail").GetString()!.ShouldContain("Rude words");
        (await visitor.PostAsJsonAsync("/api/auth/refresh", new { refreshToken = tokens.GetProperty("refreshToken").GetString() }, Ct)).StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
        clock.Offset = TimeSpan.FromMinutes(2);
        (await player.Client.GetAsync("/api/auth/me", Ct)).StatusCode.ShouldBe(HttpStatusCode.Unauthorized);

        clock.Offset = TimeSpan.FromDays(3.1);
        await (await Login(visitor, player)).ShouldBe(HttpStatusCode.OK);
    }

    [Fact]
    public async Task A_moderator_suspends_for_a_week_at_most_and_leaves_longer_ones_alone()
    {
        using var player = await factory.CreatePlayerAsync();
        using var admin = await Admin(factory);
        var (moderator, _, _) = await Moderator(factory);
        using var closing = moderator;

        (await (await Suspend(moderator, player, 8)).ShouldBe(HttpStatusCode.Forbidden)).Code().ShouldBe("staff.too_long");
        (await Suspend(moderator, player, null)).StatusCode.ShouldBe(HttpStatusCode.Forbidden);
        (await Suspend(moderator, player, 0)).StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        (await Suspend(moderator, player, 7, " ")).StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        (await Suspend(admin, player, int.MaxValue)).StatusCode.ShouldBe(HttpStatusCode.BadRequest);

        await (await Suspend(admin, player, null)).ShouldBe(HttpStatusCode.NoContent);
        (await Suspend(moderator, player, 1)).StatusCode.ShouldBe(HttpStatusCode.Forbidden);
        (await moderator.DeleteAsync($"/api/admin/players/{player.Id}/suspension", Ct)).StatusCode.ShouldBe(HttpStatusCode.Forbidden);
        using var visitor = factory.CreateApiClient();
        (await Login(visitor, player)).StatusCode.ShouldBe(HttpStatusCode.Forbidden);

        await (await admin.DeleteAsync($"/api/admin/players/{player.Id}/suspension", Ct)).ShouldBe(HttpStatusCode.NoContent);
        await (await Login(visitor, player)).ShouldBe(HttpStatusCode.OK);
        (await Suspend(admin, player with { Id = Guid.NewGuid() }, 1)).StatusCode.ShouldBe(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task A_member_of_the_staff_is_not_a_player_and_one_who_leaves_is_out()
    {
        var clock = new ShiftedClock();
        await using var host = factory.WithServices(services => services.AddSingleton<TimeProvider>(clock));
        using var admin = await Admin(host);
        var (moderator, id, email) = await Moderator(host);
        using var closing = moderator;

        (await admin.PostAsJsonAsync($"/api/admin/players/{id}/suspension", new { days = 1, reason = "No" }, Ct)).StatusCode.ShouldBe(HttpStatusCode.NotFound);
        (await admin.DeleteAsync($"/api/admin/players/{id}", Ct)).StatusCode.ShouldBe(HttpStatusCode.NotFound);
        (await moderator.PostAsJsonAsync("/api/auth/account/delete", new { password = Password }, Ct)).StatusCode.ShouldBe(HttpStatusCode.Forbidden);

        var staff = await (await admin.GetAsync("/api/admin/staff", Ct)).ShouldBe(HttpStatusCode.OK);
        staff.EnumerateArray().ShouldContain(one => one.GetProperty("email").GetString() == email);
        var me = staff.EnumerateArray().Single(one => one.GetProperty("email").GetString() == ApiFactory.AdminEmail).GetProperty("id").GetGuid();
        (await admin.DeleteAsync($"/api/admin/staff/{me}", Ct)).StatusCode.ShouldBe(HttpStatusCode.Conflict, "else nobody could be left");

        await (await admin.DeleteAsync($"/api/admin/staff/{id}", Ct)).ShouldBe(HttpStatusCode.NoContent);
        clock.Offset = TimeSpan.FromMinutes(2);
        (await moderator.GetAsync("/api/admin/reports", Ct)).StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
        using var player = await host.CreatePlayerAsync();
        (await admin.DeleteAsync($"/api/admin/staff/{player.Id}", Ct)).StatusCode.ShouldBe(HttpStatusCode.NotFound);
    }
}
