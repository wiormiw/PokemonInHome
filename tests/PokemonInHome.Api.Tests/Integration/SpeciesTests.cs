using System.Net.Http.Headers;
using PokemonInHome.Application.Species;
using PokemonInHome.Domain.Species;

namespace PokemonInHome.Api.Tests.Integration;

public sealed class SpeciesTests(ApiFactory factory)
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    [Fact]
    public async Task Lists_386_species_in_order()
    {
        using var player = await factory.CreatePlayerAsync();

        var species = (await player.Client.GetFromJsonAsync<SpeciesResponse[]>("/api/species", Ct)).ShouldNotBeNull();

        species.Select(one => one.Id).ShouldBe(Enumerable.Range(1, 386));
        species[0].ShouldBe(new SpeciesResponse(1, "Bulbasaur", "Grass", "Poison", 45, 49, 49, 65, 65, 45, 45, Region.Kanto, Place.Meadow, "Rock"));
        species[121].Name.ShouldBe("Mr. Mime");
        species[149].ShouldSatisfyAllConditions(mewtwo => mewtwo.Name.ShouldBe("Mewtwo"), mewtwo => mewtwo.Type2.ShouldBeNull(), mewtwo => mewtwo.CaptureRate.ShouldBe(3));
        species[150].ShouldSatisfyAllConditions(mew => mew.Name.ShouldBe("Mew"), mew => mew.CaptureRate.ShouldBe(45));
    }

    [Fact]
    public async Task Every_place_of_every_region_has_pokemon_and_legends_have_no_place()
    {
        using var player = await factory.CreatePlayerAsync();

        var species = (await player.Client.GetFromJsonAsync<SpeciesResponse[]>("/api/species", Ct))!;

        foreach (var region in Enum.GetValues<Region>())
            foreach (var place in Enum.GetValues<Place>())
                species.ShouldContain(one => one.Region == region && one.Place == place, $"{region} {place}");
        species[128].ShouldSatisfyAllConditions(magikarp => magikarp.Name.ShouldBe("Magikarp"), magikarp => magikarp.Place.ShouldBe(Place.Shore));
        species.Where(one => one.Place is null).Select(one => one.Id).ShouldBe(
            [144, 145, 146, 150, 151, 243, 244, 245, 249, 250, 251, 377, 378, 379, 380, 381, 382, 383, 384, 385, 386]);
    }

    [Fact]
    public async Task Second_read_uses_the_cache()
    {
        using var player = await factory.CreatePlayerAsync();
        await (await player.Client.GetAsync("/api/species", Ct)).ShouldBe(HttpStatusCode.OK);

        // The servers of other tests share the Redis, and one of them can make this server read again.
        await TestHost.EventuallyAsync(() => player.DatabaseCallsOfAsync("/api/species"), calls => calls == 0);
    }

    [Fact]
    public async Task The_browser_keeps_the_list_and_checks_it_without_a_body()
    {
        using var player = await factory.CreatePlayerAsync();
        var first = await player.Client.GetAsync("/api/species", Ct);
        await first.ShouldBe(HttpStatusCode.OK);
        first.Headers.CacheControl!.ToString().ShouldBe("max-age=3600, private");

        using var again = new HttpRequestMessage(HttpMethod.Get, "/api/species") { Headers = { IfNoneMatch = { first.Headers.ETag.ShouldNotBeNull() } } };
        var unchanged = await player.Client.SendAsync(again, Ct);
        unchanged.StatusCode.ShouldBe(HttpStatusCode.NotModified);
        (await unchanged.Content.ReadAsByteArrayAsync(Ct)).ShouldBeEmpty();

        using var old = new HttpRequestMessage(HttpMethod.Get, "/api/species") { Headers = { IfNoneMatch = { new EntityTagHeaderValue("\"older\"") } } };
        await (await player.Client.SendAsync(old, Ct)).ShouldBe(HttpStatusCode.OK);
    }

    [Fact]
    public async Task Needs_a_signed_in_player()
    {
        using var client = factory.CreateApiClient();

        var refused = await client.GetAsync("/api/species", Ct);

        await refused.ShouldBe(HttpStatusCode.Unauthorized);
        refused.Headers.CacheControl?.MaxAge.ShouldBeNull("a browser must not keep a refusal");
    }
}
