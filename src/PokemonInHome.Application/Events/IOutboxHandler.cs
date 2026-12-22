using PokemonInHome.Domain.Abstractions;

namespace PokemonInHome.Application.Events;

/// <summary>
/// Reacts to a domain event after the commit: cache invalidation, notifications. It changes no aggregates.
/// The outbox gives each event at least once, so a handler can run two times for one event: make it idempotent (tip 17.06).
/// </summary>
internal interface IOutboxHandler<in TEvent> where TEvent : IOutboxEvent
{
    Task Handle(TEvent domainEvent, CancellationToken cancellationToken);
}
