using Microsoft.AspNetCore.DataProtection.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using PokemonInHome.Application.Abstractions.Persistence;
using PokemonInHome.Domain.Abstractions;
using PokemonInHome.Domain.Players;
using PokemonInHome.Infrastructure.Identity;
using PokemonInHome.Infrastructure.Outbox;
using PokemonInHome.Infrastructure.Persistence.Conventions;

namespace PokemonInHome.Infrastructure.Persistence;

/// <summary>
/// The EF Core context for PostgreSQL. It is internal: the Application uses it as a plain <see cref="DbContext"/>.
/// </summary>
internal sealed class AppDbContext(DbContextOptions<AppDbContext> options, IServiceProvider services)
    : IdentityUserContext<AppUser, Guid>(options), IDataProtectionKeyContext
{
    /// <summary>The services of this request. The event handlers come from here, so they get this same context.</summary>
    public IServiceProvider Services => services;

    public DbSet<Player> Players => Set<Player>();

    public DbSet<DataProtectionKey> DataProtectionKeys => Set<DataProtectionKey>();

    public DbSet<OutboxMessage> OutboxMessages => Set<OutboxMessage>();

    /// <summary>One save is one transaction. A lost update, or a race for a unique value, becomes a <see cref="ConcurrencyException"/>, which the API returns as 409.</summary>
    public override async Task<int> SaveChangesAsync(bool acceptAllChangesOnSuccess, CancellationToken cancellationToken = default)
    {
        try
        {
            return await base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);
        }
        catch (DbUpdateException exception) when (exception is DbUpdateConcurrencyException
            || exception.InnerException is PostgresException { SqlState: PostgresErrorCodes.UniqueViolation })
        {
            throw new ConcurrencyException(exception);
        }
    }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        // Identity sets its table names explicitly, so the snake_case convention cannot change them.
        builder.Entity<AppUser>().ToTable("users");
        builder.Entity<IdentityUserClaim<Guid>>().ToTable("user_claims");
        builder.Entity<IdentityUserLogin<Guid>>().ToTable("user_logins");
        builder.Entity<IdentityUserToken<Guid>>().ToTable("user_tokens");
        builder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
        foreach (var root in builder.Model.GetEntityTypes().Select(type => type.ClrType).Where(type => type.IsAssignableTo(typeof(IAggregateRoot))).ToList())
        {
            builder.Entity(root).Property(nameof(AggregateRoot<>.RowVersion)).IsRowVersion();
            builder.Entity(root).Ignore(nameof(IAggregateRoot.DomainEvents));
        }
    }

    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        configurationBuilder.Conventions.Add(_ => new SnakeCaseNamingConvention());
        ValueObjectConverters.Register(configurationBuilder);
    }
}
