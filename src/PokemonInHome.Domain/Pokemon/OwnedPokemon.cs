using PokemonInHome.Domain.Abstractions;
using PokemonInHome.Domain.Encounters;
using PokemonInHome.Domain.Players;
using PokemonInHome.Domain.Species;

namespace PokemonInHome.Domain.Pokemon;

/// <summary>A caught Pokémon in the collection of its owner.</summary>
public sealed class OwnedPokemon : AggregateRoot<OwnedPokemonId>
{
    private OwnedPokemon() { }

    public PlayerId OwnerId { get; private set; }

    /// <summary>The player who caught it. It stays the same after a trade.</summary>
    public PlayerId OriginalTrainerId { get; private init; }

    public SpeciesId SpeciesId { get; private init; }

    public int Level { get; private init; }

    public Ivs Ivs { get; private init; } = null!;

    public Nickname? Nickname { get; private set; }

    public DateTimeOffset CaughtAt { get; private init; }

    public static OwnedPokemon FromEncounter(Encounter encounter, DateTimeOffset now) => new()
    {
        Id = encounter.CaughtPokemonId ?? throw new DomainException("encounter.not_caught", $"Encounter {encounter.Id} did not end with a catch."),
        OwnerId = encounter.PlayerId,
        OriginalTrainerId = encounter.PlayerId,
        SpeciesId = encounter.SpeciesId,
        Level = encounter.Level,
        Ivs = encounter.Ivs,
        CaughtAt = now,
    };

    /// <summary>Null removes the nickname.</summary>
    public void Rename(Nickname? nickname) => Nickname = nickname;

    /// <summary>Only an accepted trade calls this.</summary>
    public void TransferTo(PlayerId newOwner) => OwnerId = newOwner;
}
