using System.Text.Json;
using Microsoft.Extensions.Caching.StackExchangeRedis;
using StackExchange.Redis;
using ZiggyCreatures.Caching.Fusion;
using ZiggyCreatures.Caching.Fusion.Backplane.StackExchangeRedis;
using ZiggyCreatures.Caching.Fusion.Serialization.SystemTextJson;

namespace PokemonInHome.Infrastructure.Caching;

/// <summary>
/// FusionCache behind the <c>HybridCache</c> API, so the use cases see only <c>HybridCache</c>.
/// Memory is L1, Redis is L2, and the backplane clears L1 on the other instances.
/// When Redis is down, the cache continues with L1 and the database.
/// </summary>
internal static class CachingRegistration
{
    /// <summary>The name of the connection string. It must be the same as the Redis resource name in the AppHost.</summary>
    public const string ConnectionStringName = "redis";

    public static IHostApplicationBuilder AddCaching(this IHostApplicationBuilder builder)
    {
        var connectionString = builder.Configuration.GetConnectionString(ConnectionStringName)
            ?? throw new InvalidOperationException($"Connection string '{ConnectionStringName}' is not configured.");

        // One connection for the cache and the backplane. The app also starts when Redis is down, and connects later.
        builder.Services.AddSingleton<IConnectionMultiplexer>(_ =>
        {
            var options = ConfigurationOptions.Parse(connectionString);
            options.AbortOnConnectFail = false;
            // Without a connection, fail at once. The default queues each command for seconds, and each request then waits.
            options.BacklogPolicy = BacklogPolicy.FailFast;
            return ConnectionMultiplexer.Connect(options);
        });

        builder.Services.AddFusionCache()
            .WithDefaultEntryOptions(new FusionCacheEntryOptions
            {
                Duration = TimeSpan.FromMinutes(1),
                DistributedCacheHardTimeout = TimeSpan.FromMilliseconds(500),
                // An invalidation must reach the other instances before the notification that follows it.
                AllowBackgroundBackplaneOperations = false,
            })
            // FusionCache stores value tuples, which need IncludeFields.
            .WithSerializer(new FusionCacheSystemTextJsonSerializer(new JsonSerializerOptions { IncludeFields = true }))
            .WithDistributedCache(provider => new RedisCache(new RedisCacheOptions
            {
                ConnectionMultiplexerFactory = () => Task.FromResult(provider.GetRequiredService<IConnectionMultiplexer>()),
            }))
            .WithBackplane(provider => new RedisBackplane(new RedisBackplaneOptions
            {
                ConnectionMultiplexerFactory = () => Task.FromResult(provider.GetRequiredService<IConnectionMultiplexer>()),
            }))
            .AsHybridCache();
        return builder;
    }
}
