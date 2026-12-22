using PokemonInHome.Application.Pokedex;

namespace PokemonInHome.Api.Tests.Integration;

public sealed class PokedexTests(ApiFactory factory)
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private static async Task<PokedexResponse> Read(TestPlayer player) =>
        (await player.Client.GetFromJsonAsync<PokedexResponse>("/api/pokedex", Ct)).ShouldNotBeNull();

    [Fact]
    public async Task A_new_player_has_an_empty_pokedex()
    {
        using var player = await factory.CreatePlayerAsync();

        var pokedex = await Read(player);

        (pokedex.Seen, pokedex.Caught, pokedex.Total).ShouldBe((0, 0, 386));
        pokedex.Regions.Select(one => ($"{one.Region}", one.Caught, one.Total)).ShouldBe([("Kanto", 0, 151), ("Johto", 0, 100), ("Hoenn", 0, 135)]);
        pokedex.Entries.ShouldBeEmpty();
    }

    [Fact]
    public async Task The_second_read_uses_the_cache()
    {
        using var player = await factory.CreatePlayerAsync();
        await Read(player);

        (await player.DatabaseCallsOfAsync("/api/pokedex")).ShouldBe(0);
    }

    [Fact]
    public async Task After_a_catch_the_cached_pokedex_shows_it()
    {
        using var player = await factory.CreatePlayerAsync();
        await Read(player);

        await factory.CatchAsync(player, 25);

        var pokedex = await TestHost.EventuallyAsync(() => Read(player), pokedex => pokedex.Caught == 1);
        pokedex.Seen.ShouldBe(1);
        var pikachu = pokedex.Entries.ShouldHaveSingleItem();
        pikachu.SpeciesId.ShouldBe(25);
        pikachu.CaughtAt.ShouldNotBeNull();
    }

    [Fact]
    public async Task Each_region_has_its_own_numbers()
    {
        using var player = await factory.CreatePlayerAsync();
        await factory.KnowsAsync(player, [1, 151, 152, 251, 252, 386, 25]);

        var pokedex = await Read(player);

        pokedex.Caught.ShouldBe(7);
        pokedex.Regions.Select(one => (one.Seen, one.Caught)).ShouldBe([(3, 3), (2, 2), (2, 2)]);
    }

    [Fact]
    public async Task Another_players_catch_does_not_clear_my_pokedex()
    {
        using var player = await factory.CreatePlayerAsync();
        using var other = await factory.CreatePlayerAsync();
        await Read(player);
        await Read(other);

        await factory.CatchAsync(other, 25);

        await TestHost.EventuallyAsync(() => Read(other), pokedex => pokedex.Caught == 1);
        (await player.DatabaseCallsOfAsync("/api/pokedex")).ShouldBe(0);
    }
}
