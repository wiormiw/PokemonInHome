using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Testcontainers.PostgreSql;
using Testcontainers.Redis;

[assembly: AssemblyFixture(typeof(PokemonInHome.Api.Tests.Integration.ApiFactory))]

namespace PokemonInHome.Api.Tests.Integration;

/// <summary>
/// The real API with a temporary Postgres and Redis in Docker. It migrates at startup, the same as Development.
/// When Docker is not available, the integration tests are skipped. They do not fail.
/// </summary>
public sealed class ApiFactory : WebApplicationFactory<Program>, IAsyncLifetime
{
    private PostgreSqlContainer? _postgres;
    private RedisContainer? _redis;

    public string? DockerUnavailableReason { get; private set; }

    public async ValueTask InitializeAsync()
    {
        try
        {
            // Keep the tags the same as the AppHost.
            _postgres = new PostgreSqlBuilder("postgres:18-alpine").Build();
            _redis = new RedisBuilder("redis:8-alpine").Build();
            await Task.WhenAll(_postgres.StartAsync(), _redis.StartAsync());
        }
        catch (Exception exception) when (exception is not OutOfMemoryException)
        {
            DockerUnavailableReason = $"Docker is not available ({exception.GetType().Name}); start it to run integration tests.";
            return;
        }

        // Start the server (and its migrations) one time, before the tests run in parallel.
        using var warmUp = CreateClient();
    }

    /// <summary>HTTPS, because the session cookie is Secure and the client sends it back only over HTTPS.</summary>
    public static WebApplicationFactoryClientOptions HttpsClient => new() { BaseAddress = new Uri("https://localhost"), AllowAutoRedirect = false };

    public static string NewTrainerName() => $"T{Guid.NewGuid():N}"[..16];

    /// <summary>A client that is not signed in.</summary>
    public HttpClient CreateApiClient()
    {
        Assert.SkipWhen(DockerUnavailableReason is not null, DockerUnavailableReason ?? "");
        return CreateClient(HttpsClient);
    }

    /// <summary>Registers a new player and signs in, through the real endpoints.</summary>
    public async Task<TestPlayer> CreatePlayerAsync(string? trainerName = null)
    {
        trainerName ??= NewTrainerName();
        var client = CreateApiClient();
        var email = $"{Guid.NewGuid():N}@example.com";
        var registered = await client.PostAsJsonAsync("/api/auth/register", new { email, password = TestPlayer.Password, trainerName });
        var id = (await registered.ShouldBe(HttpStatusCode.Created)).GetProperty("id").GetGuid();
        await (await client.PostAsJsonAsync("/api/auth/login", new { email, password = TestPlayer.Password })).ShouldBe(HttpStatusCode.OK);
        return new TestPlayer(id, trainerName, email, client);
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
        builder.UseSetting("ConnectionStrings:appdb", _postgres!.GetConnectionString());
        builder.UseSetting("ConnectionStrings:redis", _redis!.GetConnectionString());
        builder.UseSetting("Database:MigrateOnStartup", "true");
        builder.UseSetting("ApiLimits:RequestsPerMinute", "100000");
        builder.UseSetting("ApiLimits:AuthRequestsPerMinute", "100000");
        // The outbox reads often, so the tests see the events quickly.
        builder.UseSetting("Outbox:PollInterval", "00:00:00.050");
    }

    public override async ValueTask DisposeAsync()
    {
        await base.DisposeAsync();
        if (_postgres is not null) await _postgres.DisposeAsync();
        if (_redis is not null) await _redis.DisposeAsync();
    }
}
