using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Hybrid;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using PokemonInHome.Infrastructure.Persistence;
using Serilog.Extensions.Logging;
using StackExchange.Redis;

namespace PokemonInHome.Api.Tests.Integration;

/// <summary>The cache and the logs use the libraries that the design chose, not the defaults of the framework.</summary>
public sealed class InfrastructureTests(ApiFactory factory)
{
    [Fact]
    public async Task Hybrid_cache_is_fusion_cache_and_uses_redis()
    {
        using var client = factory.CreateApiClient();
        var cache = factory.Services.GetRequiredService<HybridCache>();

        await cache.SetAsync("probe", 42, cancellationToken: TestContext.Current.CancellationToken);

        cache.GetType().Namespace.ShouldNotBeNull().ShouldStartWith("ZiggyCreatures");
        var redis = factory.Services.GetRequiredService<IConnectionMultiplexer>();
        redis.GetServers()[0].Keys(pattern: "*probe*").ShouldNotBeEmpty();
    }

    [Fact]
    public async Task The_DbContext_options_are_built_one_time()
    {
        using var client = factory.CreateApiClient();
        await using var first = factory.Services.CreateAsyncScope();
        await using var second = factory.Services.CreateAsyncScope();

        // To build them for each request costs about 30 KB, also when the answer comes from the cache.
        second.ServiceProvider.GetRequiredService<DbContextOptions<AppDbContext>>()
            .ShouldBeSameAs(first.ServiceProvider.GetRequiredService<DbContextOptions<AppDbContext>>());
    }

    [Fact]
    public void Serilog_is_the_only_log_provider()
    {
        using var client = factory.CreateApiClient();

        factory.Services.GetRequiredService<ILoggerFactory>().ShouldBeOfType<SerilogLoggerFactory>();
    }
}
