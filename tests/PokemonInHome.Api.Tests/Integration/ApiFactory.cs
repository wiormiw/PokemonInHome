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
    private readonly string _folder = Path.Combine(Path.GetTempPath(), $"pokemon-in-home-tests-{Guid.NewGuid():N}");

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
        SkipWithoutDocker();
        return CreateClient(HttpsClient);
    }

    internal void SkipWithoutDocker() => Assert.SkipWhen(DockerUnavailableReason is not null, DockerUnavailableReason ?? "");

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
        builder.UseSetting("ConnectionStrings:appdb", _postgres!.GetConnectionString());
        builder.UseSetting("ConnectionStrings:redis", _redis!.GetConnectionString());
        builder.UseSetting("Database:MigrateOnStartup", "true");
        builder.UseSetting("ApiLimits:RequestsPerMinute", "100000");
        builder.UseSetting("ApiLimits:AuthRequestsPerMinute", "100000");
        builder.UseSetting("Sightings:Importers:0", "*");
        builder.UseSetting("Sightings:PollInterval", "00:00:00.050");
        builder.UseSetting("Sightings:Folder", Path.Combine(_folder, "shared"));
        // The outbox reads often, so the tests see the events quickly.
        builder.UseSetting("Outbox:PollInterval", "00:00:00.050");
    }

    /// <summary>For a host with its own database. Hosts with the same database need the same folder.</summary>
    public string NewFolder() => Path.Combine(_folder, $"{Guid.NewGuid():N}");

    public override async ValueTask DisposeAsync()
    {
        await base.DisposeAsync();
        if (Directory.Exists(_folder)) Directory.Delete(_folder, recursive: true);
        if (_postgres is not null) await _postgres.DisposeAsync();
        if (_redis is not null) await _redis.DisposeAsync();
    }
}
