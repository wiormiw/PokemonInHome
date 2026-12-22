using PokemonInHome.Domain.Abstractions;

namespace PokemonInHome.Application.Events;

/// <summary>
/// Reacts to a domain event before the save that contains it, with the same DbContext. This is the only place that changes a second aggregate.
/// It never saves. To refuse, it throws, and the whole change rolls back.
/// </summary>
internal interface IInTransactionHandler<in TEvent> where TEvent : IDomainEvent
{
    Task Handle(TEvent domainEvent, CancellationToken cancellationToken);
}
