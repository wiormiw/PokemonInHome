using PokemonInHome.Domain.Abstractions;
using PokemonInHome.Domain.Players;
using PokemonInHome.Domain.Pokemon;
using PokemonInHome.Domain.Results;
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

    public Nature Nature { get; private init; }

    /// <summary>Rare colors, and nothing else. It stays with the Pokémon.</summary>
    public bool IsShiny { get; private init; }

    public EncounterState State { get; private set; }

    public DateTimeOffset StartedAt { get; private init; }

    public DateTimeOffset ExpiresAt { get; private init; }

    /// <summary>The Pokémon that this encounter gave, after a catch.</summary>
    public OwnedPokemonId? CaughtPokemonId { get; private set; }

    public static Encounter Start(PlayerId player, SpeciesId species, int level, Ivs ivs, DateTimeOffset now, bool isShiny = false, Nature nature = Nature.Hardy)
    {
        var encounter = new Encounter
        {
            Id = EncounterId.New(),
            PlayerId = player,
            SpeciesId = species,
            Level = level,
            Ivs = ivs,
            IsShiny = isShiny,
            Nature = nature,
            State = EncounterState.Active,
            StartedAt = now,
            ExpiresAt = now + EncounterRules.Lifetime,
        };
        encounter.Raise(new EncounterStarted(encounter.Id.Value, player.Value, species.Value));
        return encounter;
    }

    public bool IsActiveAt(DateTimeOffset now) => State == EncounterState.Active && now < ExpiresAt;

    public Result<ThrowOutcome> Throw(int captureRate, Random random, DateTimeOffset now)
    {
        if (State != EncounterState.Active) return EncounterErrors.NotActive;
        if (now >= ExpiresAt) return EncounterErrors.Expired;

        if (random.NextDouble() < EncounterRules.CatchChance(captureRate))
        {
            State = EncounterState.Caught;
            var pokemon = OwnedPokemonId.New();
            CaughtPokemonId = pokemon;
            Raise(new PokemonCaught(Id.Value, PlayerId.Value, SpeciesId.Value, pokemon.Value));
            return ThrowOutcome.Caught;
        }
        if (random.NextDouble() < EncounterRules.FleeChance)
        {
            State = EncounterState.Fled;
            return ThrowOutcome.Fled;
        }
        return ThrowOutcome.Missed;
    }

    /// <summary>The player walked on to a different encounter.</summary>
    public void Abandon() => State = EncounterState.Abandoned;
}
