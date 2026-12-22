using Microsoft.EntityFrameworkCore;
using PokemonInHome.Application.Abstractions.Persistence;

namespace PokemonInHome.Infrastructure.Persistence;

/// <summary>One <c>SaveChangesAsync</c>: the aggregate and its outbox rows in one transaction.</summary>
internal sealed class UnitOfWork(AppDbContext db) : IUnitOfWork
{
    public async Task SaveChangesAsync(CancellationToken cancellationToken)
    {
        try
        {
            await db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException exception)
        {
            throw new ConcurrencyException(exception);
        }
    }
}
