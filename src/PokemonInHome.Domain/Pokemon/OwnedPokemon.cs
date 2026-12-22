using System.Security.Cryptography;
using PokemonInHome.Domain.Abstractions;
using PokemonInHome.Domain.Battles;
using PokemonInHome.Domain.Encounters;
using PokemonInHome.Domain.Players;
using PokemonInHome.Domain.Results;
using PokemonInHome.Domain.Species;

namespace PokemonInHome.Domain.Pokemon;

/// <summary>A caught Pokémon in the collection of its owner.</summary>
public sealed class OwnedPokemon : AggregateRoot<OwnedPokemonId>
{
    public const int CardCodeLength = 10;

    private OwnedPokemon() { }

    /// <summary>Null after a release. The row stays, because old trades show it.</summary>
    public PlayerId? OwnerId { get; private set; }

    /// <summary>The player who caught it. It stays the same after a trade.</summary>
    public PlayerId OriginalTrainerId { get; private init; }

    public SpeciesId SpeciesId { get; private init; }

    public int Level { get; private init; }

    public Ivs Ivs { get; private init; } = null!;

    public bool IsShiny { get; private init; }

    public Nature Nature { get; private init; }

    /// <summary>Null: the owner did not choose, so it knows the first ones of its list.</summary>
    public IReadOnlyList<BattleAction>? Moves { get; private set; }

    public Nickname? Nickname { get; private set; }

    public DateTimeOffset CaughtAt { get; private init; }

    /// <summary>The code on the picture. Null: no owner made a picture yet, so nobody outside can read about it.</summary>
    public string? CardCode { get; private set; }

    public static OwnedPokemon FromEncounter(Encounter encounter, DateTimeOffset now) => new()
    {
        Id = encounter.CaughtPokemonId ?? throw new DomainException("encounter.not_caught", $"Encounter {encounter.Id} did not end with a catch."),
        OwnerId = encounter.PlayerId,
        OriginalTrainerId = encounter.PlayerId,
        SpeciesId = encounter.SpeciesId,
        Level = encounter.Level,
        Ivs = encounter.Ivs,
        IsShiny = encounter.IsShiny,
        Nature = encounter.Nature,
        CaughtAt = now,
    };

    /// <summary>One code for ever, so an old picture stays true. No letters that look like digits, because people type it.</summary>
    public string ShowToTheWorld() => CardCode ??= RandomNumberGenerator.GetString("23456789ABCDEFGHJKMNPQRSTVWXYZ", CardCodeLength);

    /// <summary>Null removes the nickname.</summary>
    public void Rename(Nickname? nickname) => Nickname = nickname;

    /// <summary>The attacks for the next battles. A new owner gets them too, and can choose others.</summary>
    public Result<Success> Learn(IReadOnlyList<BattleAction> moves, PokemonSpecies species)
    {
        if (moves.Count != MoveRules.Known || moves.Distinct().Count() != moves.Count || moves.Except(MoveRules.PoolOf(species.Type2)).Any())
            return ValidationError.For("moves", $"Choose {MoveRules.Known} different attacks of its list.");
        Moves = moves;
        return Success.Value;
    }

    /// <summary>Only an accepted trade calls this.</summary>
    public void TransferTo(PlayerId newOwner) => OwnerId = newOwner;

    /// <summary>The owner sets it free. A player always keeps one Pokémon.</summary>
    public Result<Success> Release(bool isLast)
    {
        if (OwnerId is not { } owner) return OwnedPokemonErrors.NotFound(Id);
        if (isLast) return OwnedPokemonErrors.LastOne;

        OwnerId = null;
        Raise(new PokemonReleased(Id.Value, owner.Value));
        return Success.Value;
    }

    public Result<Success> GiftTo(PlayerId recipient, bool isLast)
    {
        if (OwnerId is not { } owner) return OwnedPokemonErrors.NotFound(Id);
        if (recipient == owner) return ValidationError.For("trainerName", "This Pokémon is yours already.");
        if (isLast) return OwnedPokemonErrors.LastOne;

        OwnerId = recipient;
        Raise(new PokemonGifted(Id.Value, SpeciesId.Value, owner.Value, recipient.Value));
        return Success.Value;
    }
}
