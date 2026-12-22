namespace PokemonInHome.Domain.Abstractions;

/// <summary>
/// The entry point of an aggregate: the only object of the aggregate that code outside it may hold.
/// A command handler loads and changes one aggregate.
/// </summary>
public interface IAggregateRoot
{
    IReadOnlyList<IDomainEvent> DomainEvents { get; }

    void ClearDomainEvents();
}
