using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Caching.Hybrid;
using PokemonInHome.Application.Species;
using PokemonInHome.Application.Abstractions.Persistence;
using PokemonInHome.Infrastructure.Health;
using PokemonInHome.Infrastructure.Identity;
using PokemonInHome.Infrastructure.Outbox;
using PokemonInHome.Infrastructure.Storage;
using PokemonInHome.Infrastructure.Persistence.Interceptors;

namespace PokemonInHome.Infrastructure.Persistence;

/// <summary>The PostgreSQL database: the context, the outbox, the health check, and the migrations.</summary>
public static class PersistenceRegistration
{
    /// <summary>The name of the connection string. It must be the same as the database resource name in the AppHost.</summary>
    public const string ConnectionStringName = "appdb";

    internal static IHostApplicationBuilder AddPersistence(this IHostApplicationBuilder builder)
    {
        var connectionString = builder.Configuration.GetConnectionString(ConnectionStringName)
            ?? throw new InvalidOperationException($"Connection string '{ConnectionStringName}' is not configured.");

        builder.Services.AddSingleton<AuditableEntityInterceptor>();
        builder.Services.AddSingleton<DomainEventInterceptor>();
        builder.Services.AddSingleton<OutboxSignal>();
        builder.Services.AddSingleton<OutboxWaker>();
        // No EnableRetryOnFailure: the outbox processor starts its own transactions, and a retrying
        // execution strategy refuses those. Retry at one layer only (tip 15.05).
        builder.Services.AddDbContext<AppDbContext>((provider, options) => options
            .UseNpgsql(connectionString, npgsql => npgsql.ConfigureDataSource(source => source.ConfigureTracing(tracing =>
                // Do not trace the outbox poll. It comes every second and hides the real requests.
                tracing.ConfigureCommandFilter(command => !command.CommandText.Contains("FOR UPDATE SKIP LOCKED", StringComparison.Ordinal)))))
            // EF logs each failed save as an error, also a normal conflict, which becomes a 409. A real failure is logged where it is caught.
            .ConfigureWarnings(events => events.Log(
                (CoreEventId.SaveChangesFailed, LogLevel.Debug), (CoreEventId.OptimisticConcurrencyException, LogLevel.Debug), (RelationalEventId.CommandError, LogLevel.Debug)))
            .AddInterceptors(
                // First the events, so rows that their handlers add also get their audit times.
                provider.GetRequiredService<DomainEventInterceptor>(),
                provider.GetRequiredService<AuditableEntityInterceptor>(),
                provider.GetRequiredService<OutboxWaker>()),
            // Built one time. For each request it costs about 30 KB.
            optionsLifetime: ServiceLifetime.Singleton);

        // The use cases take the plain DbContext: it is the unit of work and the repository.
        builder.Services.AddScoped<DbContext>(provider => provider.GetRequiredService<AppDbContext>());

        builder.Services.AddScoped<IRowLocks, RowLocks>();
        builder.Services.AddScoped<IPlayerData, PlayerData>();

        // The outbox: events go out after the commit, at least once.
        builder.Services.AddOptions<OutboxOptions>().BindConfiguration(OutboxOptions.Section).ValidateDataAnnotations().ValidateOnStart();
        builder.Services.AddSingleton<OutboxSerializer>();
        builder.Services.AddHostedService<OutboxProcessor>();

        builder.Services.AddHealthChecks().AddCheck<DatabaseHealthCheck>(DatabaseHealthCheck.Name, tags: ["ready"]);
        return builder;
    }

    /// <summary>
    /// Applies the pending migrations when <c>Database:MigrateOnStartup</c> is true (Development, tests).
    /// In production, run a migration bundle as a separate deploy step, with expand/contract changes (tip 28.01).
    /// It also makes the first admin from <c>Staff:AdminEmail</c>, makes the storage bucket when <c>S3:CreateBucket</c> is true, and clears the cached species.
    /// </summary>
    public static async Task PrepareDataAsync(this IHost host)
    {
        if (host.Services.GetRequiredService<IConfiguration>().GetValue<bool>("Database:MigrateOnStartup"))
        {
            await using var scope = host.Services.CreateAsyncScope();
            await scope.ServiceProvider.GetRequiredService<AppDbContext>().Database.MigrateAsync();
        }
        await host.Services.MakeFirstAdminAsync();
        await host.Services.CreateBucketAsync();
        // This version can have other species data than the cached list.
        await host.Services.GetRequiredService<HybridCache>().RemoveAsync(SpeciesCatalog.CacheKey);
    }
}
