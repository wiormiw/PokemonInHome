using PokemonInHome.Application.Common.Paging;
using PokemonInHome.Application.Pokemon;

namespace PokemonInHome.Api.Tests.Integration;

public sealed class CollectionTests(ApiFactory factory)
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private static async Task<PagedResponse<PokemonResponse>> List(TestPlayer player, string path = "/api/pokemon") =>
        (await player.Client.GetFromJsonAsync<PagedResponse<PokemonResponse>>(path, Ct)).ShouldNotBeNull();

    private static Task<HttpResponseMessage> Rename(TestPlayer player, Guid pokemon, string? nickname) =>
        player.Client.PutAsJsonAsync($"/api/pokemon/{pokemon}/nickname", new { nickname }, Ct);

    [Fact]
    public async Task My_collection_is_paged_newest_first()
    {
        using var player = await factory.CreatePlayerAsync();
        using var other = await factory.CreatePlayerAsync();
        var first = await factory.CatchAsync(player, 25);
        var second = await factory.CatchAsync(player, 1);
        await factory.CatchAsync(other, 4);

        var page = await List(player, "/api/pokemon?pageSize=1");
        var next = await List(player, "/api/pokemon?page=2&pageSize=1");

        page.TotalCount.ShouldBe(2);
        page.Items.ShouldHaveSingleItem().Id.ShouldBe(second);
        var pikachu = next.Items.ShouldHaveSingleItem();
        pikachu.Id.ShouldBe(first);
        pikachu.SpeciesId.ShouldBe(25);
        pikachu.OriginalTrainer.ShouldBe(player.TrainerName);
        pikachu.Ivs.ShouldBe(new IvsResponse(1, 2, 3, 4, 5, 6));
    }

    [Theory]
    [InlineData("page=0", "page")]
    [InlineData("page=2147483647", "page")]
    [InlineData("pageSize=101", "pageSize")]
    [InlineData("search=a-name-that-is-longer-than-any-pokemon", "search")]
    public async Task A_page_out_of_range_is_a_validation_error(string query, string field)
    {
        using var player = await factory.CreatePlayerAsync();

        var problem = await (await player.Client.GetAsync($"/api/pokemon?{query}", Ct)).ShouldBe(HttpStatusCode.BadRequest);

        problem.GetProperty("errors").TryGetProperty(field, out _).ShouldBeTrue();
    }

    [Theory]
    [InlineData("pika", 1)]
    [InlineData("SPARK", 1)]
    [InlineData("saur", 2)]
    [InlineData("shiny", 0)]
    [InlineData("%", 0)]
    [InlineData(" ", 3)]
    public async Task A_box_can_be_searched_by_the_name_and_the_nickname(string search, int found)
    {
        using var player = await factory.CreatePlayerAsync();
        using var friend = await factory.CreatePlayerAsync();
        var pikachu = await factory.CatchAsync(player, 25);
        await factory.CatchAsync(player, 1);
        await factory.CatchAsync(player, 2);
        await (await Rename(player, pikachu, "Sparky")).ShouldBe(HttpStatusCode.NoContent);
        var words = $"search={Uri.EscapeDataString(search)}&pageSize=1";

        (await List(player, $"/api/pokemon?{words}")).TotalCount.ShouldBe(found);
        (await List(player, $"/api/pokemon?forBattle=true&{words}")).TotalCount.ShouldBe(found);
        (await List(friend, $"/api/players/{player.TrainerName}/pokemon?{words}")).TotalCount.ShouldBe(found);
    }

    [Fact]
    public async Task A_nickname_can_be_set_and_cleared()
    {
        using var player = await factory.CreatePlayerAsync();
        var id = await factory.CatchAsync(player, 25);

        await (await Rename(player, id, " Sparky ")).ShouldBe(HttpStatusCode.NoContent);
        (await List(player)).Items.ShouldHaveSingleItem().Nickname.ShouldBe("Sparky");

        await (await Rename(player, id, "")).ShouldBe(HttpStatusCode.NoContent);
        (await List(player)).Items.ShouldHaveSingleItem().Nickname.ShouldBeNull();

        await (await Rename(player, id, new string('x', 21))).ShouldBe(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task Renaming_another_players_pokemon_is_404()
    {
        using var player = await factory.CreatePlayerAsync();
        using var stranger = await factory.CreatePlayerAsync();
        var id = await factory.CatchAsync(player, 25);

        (await (await Rename(stranger, id, "Mine")).ShouldBe(HttpStatusCode.NotFound)).Code().ShouldBe("pokemon.not_found");
    }

    [Fact]
    public async Task A_collection_is_visible_by_trainer_name_in_any_case()
    {
        using var player = await factory.CreatePlayerAsync();
        using var visitor = await factory.CreatePlayerAsync();
        var id = await factory.CatchAsync(player, 25);

        (await List(visitor, $"/api/players/{player.TrainerName.ToLowerInvariant()}/pokemon")).Items.ShouldHaveSingleItem().Id.ShouldBe(id);
        (await (await visitor.Client.GetAsync("/api/players/nobody_here/pokemon", Ct)).ShouldBe(HttpStatusCode.NotFound)).Code().ShouldBe("player.not_found");
    }
}
