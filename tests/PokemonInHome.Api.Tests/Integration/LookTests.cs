using System.Text.Json;
using Microsoft.EntityFrameworkCore;

namespace PokemonInHome.Api.Tests.Integration;

/// <summary>What a trainer looks like: the owner chooses it, and friends see it.</summary>
public sealed class LookTests(ApiFactory factory)
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private static object Look(int hair = 3) => new { body = 1, skin = 1, eyes = 2, hair, hairColor = 4, hat = 2, shirt = 0, shirtColor = 9, pants = 3, pantsColor = 5, shoes = 1 };

    private static async Task<JsonElement> Get(TestPlayer player, string path) => await (await player.Client.GetAsync(path, Ct)).ShouldBe(HttpStatusCode.OK);

    [Fact]
    public async Task A_trainer_chooses_a_look_and_a_friend_sees_it()
    {
        using var ash = await factory.CreatePlayerAsync();
        using var misty = await factory.CreatePlayerAsync();
        await factory.MeetAsync(ash, misty);
        (await Get(ash, "/api/passport")).TryGetProperty("look", out _).ShouldBeFalse("nobody chose it yet");

        await (await ash.Client.PutAsJsonAsync("/api/passport/look", Look(), Ct)).ShouldBe(HttpStatusCode.NoContent);
        await (await ash.Client.PutAsJsonAsync("/api/passport/look", Look(hair: 8), Ct)).ShouldBe(HttpStatusCode.NoContent);

        var look = (await Get(ash, "/api/passport")).GetProperty("look");
        look.GetProperty("hair").GetInt32().ShouldBe(8);
        look.GetProperty("pants").GetInt32().ShouldBe(3);
        var friend = (await Get(misty, "/api/friends")).EnumerateArray().Single();
        JsonElement.DeepEquals(friend.GetProperty("look"), look).ShouldBeTrue();
        (await Get(ash, "/api/friends")).EnumerateArray().Single().TryGetProperty("look", out _).ShouldBeFalse();
    }

    [Fact]
    public async Task A_look_from_before_there_were_two_bodies_still_opens()
    {
        using var ash = await factory.CreatePlayerAsync();
        await (await ash.Client.PutAsJsonAsync("/api/passport/look", Look(), Ct)).ShouldBe(HttpStatusCode.NoContent);
        await factory.QueryAsync(db => db.Database.ExecuteSqlAsync($"update players set look = look - 'body' where id = {ash.Id}", Ct));

        var look = (await Get(ash, "/api/passport")).GetProperty("look");

        (look.GetProperty("body").GetInt32(), look.GetProperty("hair").GetInt32()).ShouldBe((0, 3));
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(12)]
    public async Task A_part_that_does_not_exist_is_refused(int hair)
    {
        using var ash = await factory.CreatePlayerAsync();

        var refused = await (await ash.Client.PutAsJsonAsync("/api/passport/look", Look(hair), Ct)).ShouldBe(HttpStatusCode.BadRequest);

        refused.GetProperty("errors").EnumerateObject().ShouldHaveSingleItem();
    }
}
