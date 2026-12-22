namespace PokemonInHome.Domain.Abstractions;

/// <summary>
/// A fact about a change in the domain, in the past tense ("EncounterStarted").
/// Its in-transaction handlers run before the save that contains the change. All of it commits or rolls back together.
/// </summary>
public interface IDomainEvent;
