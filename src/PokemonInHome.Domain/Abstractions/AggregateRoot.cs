namespace PokemonInHome.Domain.Abstractions;

/// <summary>
/// The root of an aggregate. It keeps the domain events of its changes until persistence writes them to the outbox,
/// and a row version, so a change conflicts with a parallel change to the same aggregate.
/// </summary>
public abstract class AggregateRoot<TId> : Entity<TId>, IAggregateRoot where TId : struct, IEquatable<TId>
{
    private readonly List<IDomainEvent> _domainEvents = [];

    /// <summary>
    /// The concurrency token. Postgres sets it at each change of the row (its <c>xmin</c>), so no code must raise it.
    /// A change to a child table alone does not change it: an aggregate with child rows needs its own token.
    /// </summary>
    public uint RowVersion { get; private set; }

    /// <summary>The save pipeline writes this value one time, at insert.</summary>
    public DateTimeOffset CreatedAt { get; private init; }

    /// <summary>The save pipeline writes this value at each update.</summary>
    public DateTimeOffset? UpdatedAt { get; private set; }

    public IReadOnlyList<IDomainEvent> DomainEvents => _domainEvents;

    public void ClearDomainEvents() => _domainEvents.Clear();

    protected void Raise(IDomainEvent domainEvent) => _domainEvents.Add(domainEvent);
}
