using PokemonInHome.Domain.Abstractions;

namespace PokemonInHome.Application.Events;

/// <summary>
/// Reacts to one type of domain event, after the change that raised it commits.
/// The outbox gives each event at least once, so a handler can run two times for one event: make it idempotent (tip 17.06).
/// </summary>
internal interface IDomainEventHandler<in TEvent> where TEvent : IDomainEvent
{
    Task Handle(TEvent domainEvent, CancellationToken cancellationToken);
}
