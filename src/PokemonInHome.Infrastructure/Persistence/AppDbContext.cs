using Microsoft.EntityFrameworkCore;
using PokemonInHome.Domain.TodoLists;
using PokemonInHome.Infrastructure.Outbox;
using PokemonInHome.Infrastructure.Persistence.Conventions;

namespace PokemonInHome.Infrastructure.Persistence;

/// <summary>
/// The EF Core context for PostgreSQL. It is internal: the Application sees only the repository, unit-of-work and query ports,
/// so no use case can write a query that skips the aggregate rules.
/// </summary>
internal sealed class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<TodoList> TodoLists => Set<TodoList>();

    public DbSet<OutboxMessage> OutboxMessages => Set<OutboxMessage>();

    protected override void OnModelCreating(ModelBuilder modelBuilder) =>
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);

    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        configurationBuilder.Conventions.Add(_ => new SnakeCaseNamingConvention());
        ValueObjectConverters.Register(configurationBuilder);
    }
}
