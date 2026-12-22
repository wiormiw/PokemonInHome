using System.Diagnostics;
using Microsoft.Extensions.DependencyInjection;
using PokemonInHome.Application.Pokedex;

namespace PokemonInHome.Api.Tests.Integration;

public sealed class RedisDownTests(ApiFactory factory)
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    [Fact]
    public async Task Sign_in_catch_and_pokedex_work_without_redis()
    {
        // Nothing listens on port 1.
        await using var host = factory.WithServices(services => services.AddSingleton<Random>(new AlwaysRolls(0)))
            .WithWebHostBuilder(builder => builder.UseSetting("ConnectionStrings:redis", "localhost:1"));
        using var player = await host.CreatePlayerAsync();
        (await player.Client.GetFromJsonAsync<PokedexResponse>("/api/pokedex", Ct))!.Caught.ShouldBe(0);

        var clock = Stopwatch.StartNew();
        var encounter = (await (await player.Client.PostAsync("/api/encounters", null, Ct)).ShouldBe(HttpStatusCode.Created)).GetProperty("id").GetGuid();
        await (await player.Client.PostAsync($"/api/encounters/{encounter}/throws", null, Ct)).ShouldBe(HttpStatusCode.OK);
        clock.Elapsed.ShouldBeLessThan(TimeSpan.FromSeconds(3), "a player must not wait for Redis at each click");

        await TestHost.EventuallyAsync(
            async () => (await player.Client.GetFromJsonAsync<PokedexResponse>("/api/pokedex", Ct))!, pokedex => pokedex.Caught == 1);
    }
}
