using PokemonInHome.Application.Species;

namespace PokemonInHome.Api.Tests.Integration;

public sealed class SpeciesTests(ApiFactory factory)
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    [Fact]
    public async Task Lists_151_species_in_order()
    {
        using var player = await factory.CreatePlayerAsync();

        var species = (await player.Client.GetFromJsonAsync<SpeciesResponse[]>("/api/species", Ct)).ShouldNotBeNull();

        species.Select(one => one.Id).ShouldBe(Enumerable.Range(1, 151));
        species[0].ShouldBe(new SpeciesResponse(1, "Bulbasaur", "Grass", "Poison", 45, 49, 49, 65, 65, 45, 45));
        species[121].Name.ShouldBe("Mr. Mime");
        species[149].ShouldSatisfyAllConditions(mewtwo => mewtwo.Name.ShouldBe("Mewtwo"), mewtwo => mewtwo.Type2.ShouldBeNull(), mewtwo => mewtwo.CaptureRate.ShouldBe(3));
        species[150].ShouldSatisfyAllConditions(mew => mew.Name.ShouldBe("Mew"), mew => mew.CaptureRate.ShouldBe(45));
    }

    [Fact]
    public async Task Second_read_uses_the_cache()
    {
        using var player = await factory.CreatePlayerAsync();
        await (await player.Client.GetAsync("/api/species", Ct)).ShouldBe(HttpStatusCode.OK);

        (await player.DatabaseCallsOfAsync("/api/species")).ShouldBe(0);
    }

    [Fact]
    public async Task Needs_a_signed_in_player()
    {
        using var client = factory.CreateApiClient();

        await (await client.GetAsync("/api/species", Ct)).ShouldBe(HttpStatusCode.Unauthorized);
    }
}
