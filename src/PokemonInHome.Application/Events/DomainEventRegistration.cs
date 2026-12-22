using Microsoft.Extensions.DependencyInjection.Extensions;
using PokemonInHome.Domain.Abstractions;

namespace PokemonInHome.Application.Events;

/// <summary>One line for each handler. Call each line one time: a second call runs the handler two times.</summary>
internal static class DomainEventRegistration
{
    public static IServiceCollection AddDomainEvents(this IServiceCollection services) => services
        .AddSingleton(new DomainEventRegistry())
        .AddSingleton<OutboxDispatcher>();

    /// <summary>Runs <typeparamref name="THandler"/> before the save that contains <typeparamref name="TEvent"/>, in its transaction.</summary>
    public static IServiceCollection AddInTransactionHandler<TEvent, THandler>(this IServiceCollection services)
        where TEvent : IDomainEvent
        where THandler : class, IInTransactionHandler<TEvent>
    {
        Registry(services).AddInTransaction<TEvent, THandler>();
        services.TryAddScoped<THandler>();
        return services;
    }

    /// <summary>Runs <typeparamref name="THandler"/> after the commit, at least once.</summary>
    public static IServiceCollection AddOutboxHandler<TEvent, THandler>(this IServiceCollection services)
        where TEvent : IOutboxEvent
        where THandler : class, IOutboxHandler<TEvent>
    {
        Registry(services).AddOutbox<TEvent, THandler>();
        services.TryAddScoped<THandler>();
        return services;
    }

    /// <summary>Makes an event type known to the outbox before it has a handler.</summary>
    public static IServiceCollection AddOutboxEvent<TEvent>(this IServiceCollection services) where TEvent : IOutboxEvent
    {
        Registry(services).AddOutboxType<TEvent>();
        return services;
    }

    private static DomainEventRegistry Registry(IServiceCollection services) =>
        services.SingleOrDefault(service => service.ServiceType == typeof(DomainEventRegistry))?.ImplementationInstance as DomainEventRegistry
        ?? throw new InvalidOperationException("Call AddDomainEvents() before adding events.");
}
