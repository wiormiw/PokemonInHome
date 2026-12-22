using System.Diagnostics;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using PokemonInHome.Application.Events;
using PokemonInHome.Domain.Abstractions;
using PokemonInHome.Infrastructure.Outbox;

namespace PokemonInHome.Infrastructure.Persistence.Interceptors;

/// <summary>
/// Before each save: runs the in-transaction handlers of all raised events, then adds an outbox row for each <see cref="IOutboxEvent"/>.
/// The handlers use the same DbContext, so EF saves the change, the changes of the handlers and the outbox rows in one transaction.
/// It is a singleton, so EF builds its options one time. The handlers come from the scope of the context.
/// </summary>
internal sealed class DomainEventInterceptor(DomainEventRegistry registry, TimeProvider clock) : SaveChangesInterceptor
{
    /// <summary>Handlers can raise more events. More rounds than this is a loop.</summary>
    private const int MaxRounds = 10;

    public override async ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData eventData, InterceptionResult<int> result, CancellationToken cancellationToken = default)
    {
        if (eventData.Context is { } context) await Handle(context, cancellationToken);
        return result;
    }

    /// <summary>The handlers are asynchronous. Data Protection saves its keys synchronously, and that is fine: keys raise no events.</summary>
    public override InterceptionResult<int> SavingChanges(DbContextEventData eventData, InterceptionResult<int> result) =>
        eventData.Context is { } context && TakeEvents(context).Count > 0
            ? throw new NotSupportedException("Domain events need SaveChangesAsync.")
            : result;

    private async Task Handle(DbContext context, CancellationToken cancellationToken)
    {
        var services = ((AppDbContext)context).Services;
        List<IDomainEvent> handled = [];
        for (var round = 0; round < MaxRounds; round++)
        {
            var events = TakeEvents(context);
            if (events.Count == 0)
            {
                Store(context, handled.OfType<IOutboxEvent>());
                return;
            }
            foreach (var domainEvent in events)
            {
                foreach (var handle in registry.InTransactionHandlersOf(domainEvent.GetType()))
                    await handle(services, domainEvent, cancellationToken);
            }
            handled.AddRange(events);
        }
        if (TakeEvents(context).Count > 0)
            throw new InvalidOperationException($"Domain events still raise events after {MaxRounds} rounds. The last one is {handled[^1]}.");
        Store(context, handled.OfType<IOutboxEvent>());
    }

    private void Store(DbContext context, IEnumerable<IOutboxEvent> events)
    {
        var now = clock.GetUtcNow();
        foreach (var domainEvent in events)
        {
            var (type, payload) = OutboxSerializer.Serialize(domainEvent);
            context.Add(new OutboxMessage(type, payload, now, Activity.Current?.Id));
        }
    }

    private static List<IDomainEvent> TakeEvents(DbContext context)
    {
        List<IDomainEvent> events = [];
        foreach (var entry in context.ChangeTracker.Entries<IAggregateRoot>())
        {
            events.AddRange(entry.Entity.DomainEvents);
            entry.Entity.ClearDomainEvents();
        }
        return events;
    }
}
