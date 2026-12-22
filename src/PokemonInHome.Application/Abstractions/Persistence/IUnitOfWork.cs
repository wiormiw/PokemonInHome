namespace PokemonInHome.Application.Abstractions.Persistence;

/// <summary>
/// Writes all changes of a use case in one transaction: the aggregate and its outbox messages together.
/// Only the unit-of-work decorator calls it. Handlers never save.
/// </summary>
public interface IUnitOfWork
{
    /// <exception cref="ConcurrencyException">A parallel request changed the same aggregate first.</exception>
    Task SaveChangesAsync(CancellationToken cancellationToken);
}
