using Microsoft.EntityFrameworkCore;

namespace PokemonInHome.Application.Tests.Fakes;

/// <summary>Counts the saves. It has no provider and no model, so nothing else of it works.</summary>
internal sealed class FakeDbContext() : DbContext(new DbContextOptions<FakeDbContext>())
{
    public int Saves { get; private set; }

    public override Task<int> SaveChangesAsync(bool acceptAllChangesOnSuccess, CancellationToken cancellationToken = default)
    {
        Saves++;
        return Task.FromResult(0);
    }
}
