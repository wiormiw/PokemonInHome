using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace PokemonInHome.Infrastructure.Persistence;

/// <summary>Makes the context for <c>dotnet ef</c>. It builds the model without a database or a host.</summary>
internal sealed class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
{
    public AppDbContext CreateDbContext(string[] args) =>
        new(new DbContextOptionsBuilder<AppDbContext>().UseNpgsql("Host=localhost;Database=appdb").Options, new ServiceCollection().BuildServiceProvider());
}
