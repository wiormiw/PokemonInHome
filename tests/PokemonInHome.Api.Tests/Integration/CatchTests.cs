using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using PokemonInHome.Domain.Encounters;
using PokemonInHome.Domain.Pokedex;
using PokemonInHome.Domain.Pokemon;

namespace PokemonInHome.Api.Tests.Integration;

public sealed class CatchTests(ApiFactory factory)
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private static async Task<Guid> Start(TestPlayer player) =>
        (await (await player.Client.PostAsync("/api/encounters", null, Ct)).ShouldBe(HttpStatusCode.Created)).GetProperty("id").GetGuid();

    private static Task<HttpResponseMessage> Throw(TestPlayer player, Guid encounter) =>
        player.Client.PostAsync($"/api/encounters/{encounter}/throws", null, Ct);

    [Fact]
    public async Task Catching_adds_the_pokemon_and_marks_it_caught()
    {
        await using var host = factory.WithServices(services => services.AddSingleton<Random>(new AlwaysRolls(0)));
        using var player = await host.CreatePlayerAsync();
        var id = await Start(player);

        var thrown = await (await Throw(player, id)).ShouldBe(HttpStatusCode.OK);

        thrown.GetProperty("outcome").GetString().ShouldBe("Caught");
        var encounter = await host.QueryAsync(db => db.Set<Encounter>().SingleAsync(Ct));
        var pokemon = await host.QueryAsync(db => db.Set<OwnedPokemon>().SingleAsync(Ct));
        pokemon.Id.Value.ShouldBe(thrown.GetProperty("pokemonId").GetGuid());
        (pokemon.OwnerId, pokemon.OriginalTrainerId, pokemon.SpeciesId, pokemon.Level, pokemon.Ivs)
            .ShouldBe((encounter.PlayerId, encounter.PlayerId, encounter.SpeciesId, encounter.Level, encounter.Ivs));
        (await host.QueryAsync(db => db.Set<PokedexEntry>().SingleAsync(Ct))).CaughtAt.ShouldNotBeNull();
    }

    [Fact]
    public async Task A_miss_leaves_the_encounter_active()
    {
        await using var host = factory.WithServices(services => services.AddSingleton<Random>(new AlwaysRolls(0.99)));
        using var player = await host.CreatePlayerAsync();
        var id = await Start(player);

        var thrown = await (await Throw(player, id)).ShouldBe(HttpStatusCode.OK);

        thrown.GetProperty("outcome").GetString().ShouldBe("Missed");
        thrown.TryGetProperty("pokemonId", out _).ShouldBeFalse("the API leaves out null values");
        await (await player.Client.GetAsync("/api/encounters/active", Ct)).ShouldBe(HttpStatusCode.OK);
    }

    [Fact]
    public async Task Two_simultaneous_throws_give_at_most_one_pokemon()
    {
        await using var host = factory.WithServices(services => services.AddSingleton<Random>(new AlwaysRolls(0)));
        using var player = await host.CreatePlayerAsync();
        var id = await Start(player);

        var responses = await Task.WhenAll(Throw(player, id), Throw(player, id));

        responses.Select(response => response.StatusCode).ShouldBe([HttpStatusCode.OK, HttpStatusCode.Conflict], ignoreOrder: true);
        (await host.QueryAsync(db => db.Set<OwnedPokemon>().CountAsync(Ct))).ShouldBe(1);
    }

    [Fact]
    public async Task An_expired_encounter_is_gone()
    {
        var clock = new ShiftedClock();
        await using var host = factory.WithServices(services => services.AddSingleton<TimeProvider>(clock));
        using var player = await host.CreatePlayerAsync();
        var id = await Start(player);
        clock.Offset = TimeSpan.FromMinutes(5);

        (await (await Throw(player, id)).ShouldBe(HttpStatusCode.Conflict)).Code().ShouldBe("encounter.expired");
        await (await player.Client.GetAsync("/api/encounters/active", Ct)).ShouldBe(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Throwing_at_another_players_encounter_is_404()
    {
        using var player = await factory.CreatePlayerAsync();
        using var stranger = await factory.CreatePlayerAsync();
        var id = await Start(player);

        (await (await Throw(stranger, id)).ShouldBe(HttpStatusCode.NotFound)).Code().ShouldBe("encounter.not_found");
    }
}
