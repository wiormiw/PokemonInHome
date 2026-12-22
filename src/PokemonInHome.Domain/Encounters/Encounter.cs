using PokemonInHome.Domain.Abstractions;
using PokemonInHome.Domain.Players;
using PokemonInHome.Domain.Species;

namespace PokemonInHome.Domain.Encounters;

/// <summary>A wild Pokémon in front of one player. The server rolls everything about it at the start.</summary>
public sealed class Encounter : AggregateRoot<EncounterId>
{
    private Encounter() { }

    public PlayerId PlayerId { get; private init; }

    public SpeciesId SpeciesId { get; private init; }

    public int Level { get; private init; }

    public Ivs Ivs { get; private init; } = null!;

    public EncounterState State { get; private set; }

    public DateTimeOffset StartedAt { get; private init; }

    public DateTimeOffset ExpiresAt { get; private init; }

    public static Encounter Start(PlayerId player, SpeciesId species, int level, Ivs ivs, DateTimeOffset now)
    {
        var encounter = new Encounter
        {
            Id = EncounterId.New(),
            PlayerId = player,
            SpeciesId = species,
            Level = level,
            Ivs = ivs,
            State = EncounterState.Active,
            StartedAt = now,
            ExpiresAt = now + EncounterRules.Lifetime,
        };
        encounter.Raise(new EncounterStarted(encounter.Id.Value, player.Value, species.Value));
        return encounter;
    }

    public bool IsActiveAt(DateTimeOffset now) => State == EncounterState.Active && now < ExpiresAt;

    /// <summary>The player walked on to a different encounter.</summary>
    public void Abandon() => State = EncounterState.Abandoned;
}
