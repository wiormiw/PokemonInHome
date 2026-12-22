using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using PokemonInHome.Domain.Chats;
using PokemonInHome.Domain.Players;
using PokemonInHome.Domain.Pokemon;

namespace PokemonInHome.Api.Tests.Integration;

/// <summary>A deleted account takes everything personal with it, and nothing away from the other trainers.</summary>
public sealed class DeleteAccountTests(ApiFactory factory)
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private static Task<HttpResponseMessage> Delete(TestPlayer player, string password = TestPlayer.Password) =>
        player.Client.PostAsJsonAsync("/api/auth/account/delete", new { password }, Ct);

    private static async Task<JsonElement> Get(TestPlayer player, string path) => await (await player.Client.GetAsync(path, Ct)).ShouldBe(HttpStatusCode.OK);

    private static async Task<Guid> Made(TestPlayer player, string path, object body) =>
        (await (await player.Client.PostAsJsonAsync(path, body, Ct)).ShouldBe(HttpStatusCode.Created)).GetProperty("id").GetGuid();

    [Fact]
    public async Task It_needs_the_password_and_then_the_email_is_free_again()
    {
        using var player = await factory.CreatePlayerAsync();
        (await (await Delete(player, "not the password")).ShouldBe(HttpStatusCode.BadRequest)).GetProperty("errors").TryGetProperty("password", out _).ShouldBeTrue();
        await Get(player, "/api/passport");

        await (await Delete(player)).ShouldBe(HttpStatusCode.NoContent);

        (await player.Client.GetAsync("/api/auth/me", Ct)).StatusCode.ShouldBe(HttpStatusCode.Unauthorized, "the cookie is gone at once");
        using var visitor = factory.CreateApiClient();
        (await visitor.PostAsJsonAsync("/api/auth/login", new { player.Email, TestPlayer.Password }, Ct)).StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
        await (await visitor.PostAsJsonAsync("/api/auth/register",
            new { player.Email, TestPlayer.Password, player.TrainerName, hometown = "Kanto" }, Ct)).ShouldBe(HttpStatusCode.Created);
    }

    [Fact]
    public async Task Friends_keep_their_pokemon_and_their_records_but_not_the_name_or_the_words()
    {
        using var ash = await factory.CreatePlayerAsync();
        using var misty = await factory.CreatePlayerAsync();
        using var brock = await factory.CreatePlayerAsync();
        await factory.MeetAsync(ash, misty, brock);
        await factory.GoOnlineAsync(ash, misty);
        var (pikachu, eevee, staryu) = (await factory.CatchAsync(ash, 25), await factory.CatchAsync(ash, 133), await factory.CatchAsync(misty, 120));
        var gift = await factory.CatchAsync(ash, 39);
        await (await ash.Client.PostAsJsonAsync($"/api/pokemon/{gift}/gift", new { trainerName = misty.TrainerName }, Ct)).ShouldBe(HttpStatusCode.NoContent);
        await Made(ash, $"/api/friends/{misty.TrainerName}/messages", new { text = "Hello from Ash" });
        await Made(misty, $"/api/friends/{ash.TrainerName}/messages", new { text = "Hello Ash" });
        await Made(misty, "/api/trades", new { offeredPokemonId = staryu, requestedPokemonId = eevee });
        var group = await Made(ash, "/api/groups", new { name = "Divers" });
        await (await ash.Client.PostAsJsonAsync($"/api/groups/{group}/invites", new { trainerName = misty.TrainerName }, Ct)).ShouldBe(HttpStatusCode.NoContent);
        await (await misty.Client.PostAsync($"/api/groups/{group}/join", null, Ct)).ShouldBe(HttpStatusCode.NoContent);
        await Made(ash, $"/api/groups/{group}/messages", new { text = "Hello divers" });
        var battle = await Made(ash, "/api/battles", new { opponent = misty.TrainerName, pokemonIds = (Guid[])[pikachu] });
        await (await misty.Client.PostAsJsonAsync($"/api/battles/{battle}/accept", new { pokemonIds = (Guid[])[staryu] }, Ct)).ShouldBe(HttpStatusCode.NoContent);

        await (await Delete(ash)).ShouldBe(HttpStatusCode.NoContent);

        var box = (await Get(misty, "/api/pokemon")).GetProperty("items").EnumerateArray().ToList();
        box.Single(one => one.GetProperty("id").GetGuid() == gift).GetProperty("originalTrainer").GetString()!.ShouldStartWith("Deleted_");
        (await Get(misty, "/api/battles")).GetProperty("won").GetInt32().ShouldBe(1);
        (await Get(misty, "/api/trades")).GetProperty("open").GetArrayLength().ShouldBe(0);
        (await Get(misty, "/api/friends")).EnumerateArray().Select(one => one.GetProperty("trainerName").GetString()).ShouldBe([brock.TrainerName]);
        var chats = await Get(misty, "/api/chats");
        chats.GetProperty("friends").GetArrayLength().ShouldBe(0);
        chats.GetProperty("groups").EnumerateArray().Single().GetProperty("members").EnumerateArray().Select(one => one.GetString()).ShouldBe([misty.TrainerName]);
        (await Get(misty, $"/api/groups/{group}/messages")).GetProperty("items").GetArrayLength().ShouldBe(0);
        foreach (var path in (string[])["/api/pokemon", "/api/battles", "/api/trades", "/api/friends", "/api/chats", "/api/feed", "/api/gifts"])
            (await misty.Client.GetStringAsync(path, Ct)).ShouldNotContain(ash.TrainerName);

        var id = new PlayerId(ash.Id);
        (await factory.QueryAsync(db => db.Set<OwnedPokemon>().CountAsync(one => one.OwnerId == id, Ct))).ShouldBe(0);
        var name = await factory.QueryAsync(db => db.Set<Player>().Where(one => one.Id == id).Select(one => one.Name).SingleAsync(Ct));
        (await misty.Client.PostAsJsonAsync("/api/friends", new { trainerName = name.Value }, Ct)).StatusCode.ShouldBe(HttpStatusCode.NotFound, "nobody is there any more");
    }

    [Fact]
    public async Task Reported_words_wait_for_the_moderator_and_go_when_the_report_is_closed()
    {
        using var ash = await factory.CreatePlayerAsync();
        using var misty = await factory.CreatePlayerAsync();
        await factory.MeetAsync(ash, misty);
        var message = await Made(ash, $"/api/friends/{misty.TrainerName}/messages", new { text = "Something rude" });
        await (await misty.Client.PostAsync($"/api/messages/{message}/report", null, Ct)).ShouldBe(HttpStatusCode.NoContent);
        await (await Delete(ash)).ShouldBe(HttpStatusCode.NoContent);
        Task<bool> IsThere() => factory.QueryAsync(db => db.Set<ChatMessage>().AnyAsync(one => one.Id == new ChatMessageId(message), Ct));
        (await IsThere()).ShouldBeTrue("nobody can delete a report by leaving");

        using var admin = factory.CreateApiClient();
        await (await admin.PostAsJsonAsync("/api/auth/login", new { email = ApiFactory.AdminEmail, password = ApiFactory.AdminPassword }, Ct)).ShouldBe(HttpStatusCode.OK);
        await (await admin.PostAsync($"/api/admin/reports/{message}/close", null, Ct)).ShouldBe(HttpStatusCode.NoContent);
        (await IsThere()).ShouldBeFalse();
    }

    [Fact]
    public async Task An_admin_deletes_a_player_too_and_only_one_time()
    {
        using var player = await factory.CreatePlayerAsync();
        using var admin = factory.CreateApiClient();
        await (await admin.PostAsJsonAsync("/api/auth/login", new { email = ApiFactory.AdminEmail, password = ApiFactory.AdminPassword }, Ct)).ShouldBe(HttpStatusCode.OK);

        await (await admin.DeleteAsync($"/api/admin/players/{player.Id}", Ct)).ShouldBe(HttpStatusCode.NoContent);
        (await admin.DeleteAsync($"/api/admin/players/{player.Id}", Ct)).StatusCode.ShouldBe(HttpStatusCode.NotFound);

        using var visitor = factory.CreateApiClient();
        (await visitor.PostAsJsonAsync("/api/auth/login", new { player.Email, TestPlayer.Password }, Ct)).StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
    }
}
