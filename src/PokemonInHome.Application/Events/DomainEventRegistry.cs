using PokemonInHome.Domain.Abstractions;

namespace PokemonInHome.Application.Events;

/// <summary>
/// The event types and their handlers, filled one line at a time by <see cref="DomainEventRegistration"/>. There is no assembly scan.
/// The outbox stores each event under its <see cref="Name"/>, so a renamed class still reads its old messages.
/// </summary>
public sealed class DomainEventRegistry
{
    private readonly Dictionary<string, Type> _outboxTypes = new(StringComparer.Ordinal);
    private readonly Dictionary<Type, List<Func<IServiceProvider, IDomainEvent, CancellationToken, Task>>> _inTransaction = [];
    private readonly Dictionary<Type, List<Func<IServiceProvider, IDomainEvent, CancellationToken, Task>>> _outbox = [];

    /// <summary>The name of an event type in the outbox. It is the class name: keep it when you move the class.</summary>
    public static string Name(Type eventType) => eventType.Name;

    /// <summary>The event type of an outbox message, or null for a type that this version of the app does not know.</summary>
    public Type? Find(string name) => _outboxTypes.GetValueOrDefault(name);

    public IReadOnlyList<Func<IServiceProvider, IDomainEvent, CancellationToken, Task>> InTransactionHandlersOf(Type eventType) =>
        _inTransaction.TryGetValue(eventType, out var handlers) ? handlers : [];

    public IReadOnlyList<Func<IServiceProvider, IDomainEvent, CancellationToken, Task>> OutboxHandlersOf(Type eventType) =>
        _outbox.TryGetValue(eventType, out var handlers) ? handlers : [];

    internal void AddInTransaction<TEvent, THandler>() where TEvent : IDomainEvent where THandler : IInTransactionHandler<TEvent> =>
        HandlersIn(_inTransaction, typeof(TEvent)).Add((services, domainEvent, cancellationToken) =>
            services.GetRequiredService<THandler>().Handle((TEvent)domainEvent, cancellationToken));

    internal void AddOutbox<TEvent, THandler>() where TEvent : IOutboxEvent where THandler : IOutboxHandler<TEvent>
    {
        AddOutboxType<TEvent>();
        HandlersIn(_outbox, typeof(TEvent)).Add((services, domainEvent, cancellationToken) =>
            services.GetRequiredService<THandler>().Handle((TEvent)domainEvent, cancellationToken));
    }

    internal void AddOutboxType<TEvent>() where TEvent : IOutboxEvent
    {
        var name = Name(typeof(TEvent));
        if (!_outboxTypes.TryAdd(name, typeof(TEvent)) && _outboxTypes[name] != typeof(TEvent))
            throw new InvalidOperationException($"Two event types have the outbox name '{name}': {_outboxTypes[name]} and {typeof(TEvent)}.");
    }

    private static List<Func<IServiceProvider, IDomainEvent, CancellationToken, Task>> HandlersIn(
        Dictionary<Type, List<Func<IServiceProvider, IDomainEvent, CancellationToken, Task>>> kind, Type eventType) =>
        kind.TryGetValue(eventType, out var handlers) ? handlers : kind[eventType] = [];
}
