using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using DotNet.Testcontainers.Builders;
using DotNet.Testcontainers.Containers;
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
    private const string StorageKey = "test-storage-key";
    private const int StoragePort = 9000;
    private const int MailPort = 1025;
    private const int MailboxPort = 8025;

    private PostgreSqlContainer? _postgres;
    private RedisContainer? _redis;
    private IContainer? _storage;
    private IContainer? _mail;

    /// <summary>Where the tests read the emails.</summary>
    public Uri Mailbox => new($"http://{_mail!.Hostname}:{_mail.GetMappedPublicPort(MailboxPort)}");

    public string? DockerUnavailableReason { get; private set; }

    public async ValueTask InitializeAsync()
    {
        try
        {
            // Keep the tags the same as the AppHost.
            // Each test host has its own database and its own connections. 100 is too few for them.
            _postgres = new PostgreSqlBuilder("postgres:18-alpine").WithCommand("-c", "max_connections=300").Build();
            _redis = new RedisBuilder("redis:8-alpine").Build();
            _storage = new ContainerBuilder("rustfs/rustfs:1.1.0")
                .WithEnvironment("RUSTFS_ACCESS_KEY", StorageKey).WithEnvironment("RUSTFS_SECRET_KEY", StorageKey)
                .WithPortBinding(StoragePort, assignRandomHostPort: true)
                .WithWaitStrategy(Wait.ForUnixContainer().UntilHttpRequestIsSucceeded(request => request.ForPort(StoragePort).ForPath("/health")))
                .Build();
            _mail = new ContainerBuilder("axllent/mailpit:v1.21.8")
                // Else it looks up the name of each client first, and in a container that takes 10 seconds.
                .WithEnvironment("MP_SMTP_DISABLE_RDNS", "true")
                .WithPortBinding(MailPort, assignRandomHostPort: true).WithPortBinding(MailboxPort, assignRandomHostPort: true)
                .WithWaitStrategy(Wait.ForUnixContainer().UntilHttpRequestIsSucceeded(request => request.ForPort(MailboxPort).ForPath("/readyz")))
                .Build();
            await Task.WhenAll(_postgres.StartAsync(), _redis.StartAsync(), _storage.StartAsync(), _mail.StartAsync());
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

    public const string AdminEmail = "admin@staff.example.com";
    public const string AdminPassword = "first admin password";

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
        builder.UseSetting("Staff:AdminEmail", AdminEmail);
        builder.UseSetting("Staff:AdminPassword", AdminPassword);
        builder.UseSetting("Sightings:Importers:0", "*");
        builder.UseSetting("Sightings:PollInterval", "00:00:00.050");
        builder.UseSetting("S3:Endpoint", $"http://{_storage!.Hostname}:{_storage.GetMappedPublicPort(StoragePort)}");
        builder.UseSetting("S3:AccessKey", StorageKey);
        builder.UseSetting("S3:SecretKey", StorageKey);
        builder.UseSetting("S3:CreateBucket", "true");
        builder.UseSetting("Mail:Host", _mail!.Hostname);
        builder.UseSetting("Mail:Port", $"{_mail.GetMappedPublicPort(MailPort)}");
        builder.UseSetting("Mail:Tls", "false");
        builder.UseSetting("Mail:From", "game@example.com");
        builder.UseSetting("Mail:GameUrl", "https://game.test");
        // The outbox reads often, so the tests see the events quickly.
        builder.UseSetting("Outbox:PollInterval", "00:00:00.050");
    }

    public override async ValueTask DisposeAsync()
    {
        await base.DisposeAsync();
        if (_postgres is not null) await _postgres.DisposeAsync();
        if (_redis is not null) await _redis.DisposeAsync();
        if (_storage is not null) await _storage.DisposeAsync();
        if (_mail is not null) await _mail.DisposeAsync();
    }
}
