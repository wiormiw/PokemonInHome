using Microsoft.Extensions.Diagnostics.HealthChecks;
using PokemonInHome.Infrastructure.Persistence;

namespace PokemonInHome.Infrastructure.Health;

/// <summary>
/// The readiness check of the database: can the app open a connection and run a query?
/// It is tagged "ready", never "live": a database that is down must not restart every replica (tip 18.03).
/// </summary>
internal sealed class DatabaseHealthCheck(AppDbContext db) : IHealthCheck
{
    public const string Name = "database";

    public async Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken cancellationToken = default) =>
        await db.Database.CanConnectAsync(cancellationToken)
            ? HealthCheckResult.Healthy()
            : new HealthCheckResult(context.Registration.FailureStatus, "The database does not answer.");
}
