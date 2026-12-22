namespace PokemonInHome.Domain.Abstractions;

/// <summary>
/// A domain event that also has work after the commit, such as cache invalidation and notifications. It is stored in the outbox with the change.
/// Use only primitive values and ids: it is stored as JSON and read again later, maybe by a newer version of the app.
/// </summary>
public interface IOutboxEvent : IDomainEvent;
