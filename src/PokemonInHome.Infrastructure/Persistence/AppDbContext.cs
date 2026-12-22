using Microsoft.EntityFrameworkCore;
using PokemonInHome.Application.Abstractions.Persistence;
using PokemonInHome.Domain.TodoLists;
using PokemonInHome.Infrastructure.Outbox;
using PokemonInHome.Infrastructure.Persistence.Conventions;

namespace PokemonInHome.Infrastructure.Persistence;

/// <summary>
/// The EF Core context for PostgreSQL. It is internal: the Application sees only the repository and query ports, and saves it as a plain <see cref="DbContext"/>,
/// so no use case can write a query that skips the aggregate rules.
/// </summary>
internal sealed class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<TodoList> TodoLists => Set<TodoList>();

    public DbSet<OutboxMessage> OutboxMessages => Set<OutboxMessage>();

    /// <summary>One save is one transaction. A lost update becomes a <see cref="ConcurrencyException"/>, which the API returns as 409.</summary>
    public override async Task<int> SaveChangesAsync(bool acceptAllChangesOnSuccess, CancellationToken cancellationToken = default)
    {
        try
        {
            return await base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);
        }
        catch (DbUpdateConcurrencyException exception)
        {
            throw new ConcurrencyException(exception);
        }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder) =>
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);

    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        configurationBuilder.Conventions.Add(_ => new SnakeCaseNamingConvention());
        ValueObjectConverters.Register(configurationBuilder);
    }
}
