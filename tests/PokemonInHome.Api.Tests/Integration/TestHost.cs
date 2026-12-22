using System.Diagnostics;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;
using PokemonInHome.Domain.Encounters;
using PokemonInHome.Domain.Players;
using PokemonInHome.Domain.Pokedex;
using PokemonInHome.Domain.Species;
using PokemonInHome.Infrastructure.Persistence;

namespace PokemonInHome.Api.Tests.Integration;

internal static class TestHost
{
    /// <summary>
    /// The same app with changed services and its own empty database in the same Postgres.
    /// Each host sends outbox messages, so with a shared database a different host could take the events of the test.
    /// </summary>
    public static WebApplicationFactory<Program> WithServices(this ApiFactory factory, Action<IServiceCollection> change)
    {
        var own = factory.NewDatabase();
        return factory.WithWebHostBuilder(builder => builder.UseSetting("ConnectionStrings:appdb", own).ConfigureTestServices(change));
    }

    /// <summary>The connection string of a database that does not exist yet. The migrations of the host make it.</summary>
    public static string NewDatabase(this ApiFactory factory)
    {
        factory.CreateApiClient().Dispose();
        var shared = factory.Services.GetRequiredService<IConfiguration>().GetConnectionString("appdb");
        return new NpgsqlConnectionStringBuilder(shared) { Database = $"test_{Guid.NewGuid():N}" }.ConnectionString;
    }

    /// <summary>A second instance of the app on a real port, with the same database and Redis.</summary>
    public static WebApplicationFactory<Program> OnKestrel(this ApiFactory factory)
    {
        factory.CreateApiClient().Dispose();
        var host = factory.WithWebHostBuilder(_ => { });
        // A free port for each host. UseKestrel(0) takes the default port 5000, and two tests cannot share that.
        host.UseKestrel(kestrel => kestrel.Listen(IPAddress.Loopback, 0));
        host.StartServer();
        return host;
    }

    /// <summary>Signs in again, the same as the mobile app does.</summary>
    public static async Task<string> BearerTokenAsync(this TestPlayer player)
    {
        var login = await player.Client.PostAsJsonAsync("/api/auth/login?bearer=true", new { player.Email, TestPlayer.Password });
        return (await login.ShouldBe(HttpStatusCode.OK)).GetProperty("accessToken").GetString()!;
    }

    /// <summary>Registers a new player and signs in, through the real endpoints.</summary>
    public static async Task<TestPlayer> CreatePlayerAsync(this WebApplicationFactory<Program> host, string? trainerName = null, string hometown = "Kanto")
    {
        (host as ApiFactory)?.SkipWithoutDocker();
        trainerName ??= ApiFactory.NewTrainerName();
        var client = host.CreateClient(ApiFactory.HttpsClient);
        var email = $"{Guid.NewGuid():N}@example.com";
        var registered = await client.PostAsJsonAsync("/api/auth/register", new { email, password = TestPlayer.Password, trainerName, hometown });
        var id = (await registered.ShouldBe(HttpStatusCode.Created)).GetProperty("id").GetGuid();
        await (await client.PostAsJsonAsync("/api/auth/login", new { email, password = TestPlayer.Password })).ShouldBe(HttpStatusCode.OK);
        return new TestPlayer(id, trainerName, email, client);
    }

    /// <summary>Gives the player a Pokémon of this species, with a sure throw. The domain and the save do the rest, the same as in the app.</summary>
    public static async Task<Guid> CatchAsync(this WebApplicationFactory<Program> host, TestPlayer player, int species)
    {
        await using var scope = host.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var encounter = Encounter.Start(new PlayerId(player.Id), new SpeciesId(species), 5, new Ivs(1, 2, 3, 4, 5, 6), DateTimeOffset.UtcNow);
        db.Add(encounter);
        await db.SaveChangesAsync();
        encounter.Throw(255, new AlwaysRolls(0), DateTimeOffset.UtcNow);
        await db.SaveChangesAsync();
        return encounter.CaughtPokemonId!.Value.Value;
    }

    /// <summary>Fills in the Pokédex without the encounters.</summary>
    public static async Task KnowsAsync(this WebApplicationFactory<Program> host, TestPlayer player, IEnumerable<int> species)
    {
        await using var scope = host.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var owner = new PlayerId(player.Id);
        var known = await db.Set<PokedexEntry>().Where(entry => entry.PlayerId == owner).ToDictionaryAsync(entry => entry.SpeciesId.Value);
        foreach (var id in species)
        {
            if (!known.TryGetValue(id, out var entry)) db.Add(entry = PokedexEntry.See(owner, new SpeciesId(id), DateTimeOffset.UtcNow));
            entry.MarkCaught(DateTimeOffset.UtcNow);
        }
        await db.SaveChangesAsync();
    }

    /// <summary>Makes all these trainers friends of each other.</summary>
    public static async Task MeetAsync(this WebApplicationFactory<Program> host, params TestPlayer[] players)
    {
        await using var scope = host.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        for (var i = 0; i < players.Length; i++)
        {
            for (var j = i + 1; j < players.Length; j++)
            {
                var friendship = (Friendship)Friendship.Ask(new PlayerId(players[i].Id), new PlayerId(players[j].Id)).Value!;
                friendship.Accept(new PlayerId(players[j].Id), DateTimeOffset.UtcNow);
                // Without the messages: a test waits only for its own.
                friendship.ClearDomainEvents();
                db.Add(friendship);
            }
        }
        await db.SaveChangesAsync();
    }

    /// <summary>The trainers have the game open for the whole test.</summary>
    public static async Task GoOnlineAsync(this WebApplicationFactory<Program> host, params TestPlayer[] players)
    {
        await using var scope = host.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        db.AddRange(players.Select(player => new PlayerConnection($"{Guid.NewGuid():N}", new PlayerId(player.Id), DateTimeOffset.UtcNow.AddDays(1))));
        await db.SaveChangesAsync();
    }

    /// <summary>Looks for a wild Pokémon in a place.</summary>
    public static Task<HttpResponseMessage> LookAsync(this TestPlayer player, string place = "Meadow") =>
        player.Client.PostAsJsonAsync("/api/encounters", new { place });

    /// <summary>GETs the path and counts its database commands. Other tests run at the same time, so it counts only the trace of this request.</summary>
    public static async Task<int> DatabaseCallsOfAsync(this TestPlayer player, string path)
    {
        var trace = ActivityTraceId.CreateRandom();
        var calls = 0;
        using var listener = new ActivityListener
        {
            ShouldListenTo = source => source.Name is "Npgsql" or "Microsoft.AspNetCore",
            Sample = (ref ActivityCreationOptions<ActivityContext> _) => ActivitySamplingResult.AllData,
            ActivityStopped = activity => { if (activity.TraceId == trace && activity.Source.Name == "Npgsql") Interlocked.Increment(ref calls); },
        };
        ActivitySource.AddActivityListener(listener);
        using var request = new HttpRequestMessage(HttpMethod.Get, path);
        request.Headers.Add("traceparent", $"00-{trace}-{ActivitySpanId.CreateRandom()}-01");
        await (await player.Client.SendAsync(request)).ShouldBe(HttpStatusCode.OK);
        return calls;
    }

    /// <summary>Reads the database with a new DbContext, so nothing comes from the change tracker of the app.</summary>
    public static async Task<T> QueryAsync<T>(this WebApplicationFactory<Program> host, Func<AppDbContext, Task<T>> query)
    {
        await using var scope = host.Services.CreateAsyncScope();
        return await query(scope.ServiceProvider.GetRequiredService<AppDbContext>());
    }

    /// <summary>Waits for work that happens after the response, such as the outbox.</summary>
    public static async Task<T> EventuallyAsync<T>(Func<Task<T>> read, Func<T, bool> done)
    {
        var deadline = DateTimeOffset.UtcNow.AddSeconds(10);
        while (true)
        {
            var value = await read();
            if (done(value)) return value;
            if (DateTimeOffset.UtcNow > deadline) throw new TimeoutException($"Still not done after 10 seconds: {value}");
            await Task.Delay(25);
        }
    }
}
