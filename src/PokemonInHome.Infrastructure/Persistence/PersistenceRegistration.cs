using Microsoft.EntityFrameworkCore;
using PokemonInHome.Application.Abstractions.Persistence;
using PokemonInHome.Application.TodoLists;
using PokemonInHome.Domain.TodoLists;
using PokemonInHome.Infrastructure.Health;
using PokemonInHome.Infrastructure.Outbox;
using PokemonInHome.Infrastructure.Persistence.Interceptors;
using PokemonInHome.Infrastructure.Persistence.Queries;
using PokemonInHome.Infrastructure.Persistence.Repositories;

namespace PokemonInHome.Infrastructure.Persistence;

/// <summary>The PostgreSQL database: the context, the ports it implements, the outbox, the health check, and the migrations.</summary>
public static class PersistenceRegistration
{
    /// <summary>The name of the connection string. It must be the same as the database resource name in the AppHost.</summary>
    public const string ConnectionStringName = "appdb";

    internal static IHostApplicationBuilder AddPersistence(this IHostApplicationBuilder builder)
    {
        var connectionString = builder.Configuration.GetConnectionString(ConnectionStringName)
            ?? throw new InvalidOperationException($"Connection string '{ConnectionStringName}' is not configured.");

        builder.Services.AddSingleton<AuditableEntityInterceptor>();
        builder.Services.AddSingleton<OutboxInterceptor>();
        // No EnableRetryOnFailure: the outbox processor starts its own transactions, and a retrying
        // execution strategy refuses those. Retry at one layer only (tip 15.05).
        builder.Services.AddDbContext<AppDbContext>((provider, options) => options
            .UseNpgsql(connectionString)
            .AddInterceptors(
                provider.GetRequiredService<AuditableEntityInterceptor>(),
                provider.GetRequiredService<OutboxInterceptor>()));

        // The ports of the Application and the Domain.
        builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
        builder.Services.AddScoped<ITodoListRepository, TodoListRepository>();
        builder.Services.AddScoped<ITodoListQueries, TodoListQueries>();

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
    /// </summary>
    public static async Task MigrateDatabaseAsync(this IHost host)
    {
        if (!host.Services.GetRequiredService<IConfiguration>().GetValue<bool>("Database:MigrateOnStartup")) return;
        await using var scope = host.Services.CreateAsyncScope();
        await scope.ServiceProvider.GetRequiredService<AppDbContext>().Database.MigrateAsync();
    }
}
