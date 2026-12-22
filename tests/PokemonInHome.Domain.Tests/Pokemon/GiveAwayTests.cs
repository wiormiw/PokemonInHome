using PokemonInHome.Domain.Encounters;
using PokemonInHome.Domain.Players;
using PokemonInHome.Domain.Pokemon;
using PokemonInHome.Domain.Results;
using PokemonInHome.Domain.Species;

namespace PokemonInHome.Domain.Tests.Pokemon;

public sealed class GiveAwayTests
{
    private static readonly PlayerId Ash = PlayerId.New();

    private static OwnedPokemon Pikachu()
    {
        var encounter = Encounter.Start(Ash, new SpeciesId(25), 5, new Ivs(0, 0, 0, 0, 0, 0), DateTimeOffset.UnixEpoch);
        encounter.Throw(255, new SureThrow(), DateTimeOffset.UnixEpoch);
        return OwnedPokemon.FromEncounter(encounter, DateTimeOffset.UnixEpoch);
    }

    [Fact]
    public void A_released_pokemon_has_no_owner_and_cannot_be_given_away_again()
    {
        var pikachu = Pikachu();

        pikachu.Release(isLast: false).Value.ShouldBeOfType<Success>();

        pikachu.OwnerId.ShouldBeNull();
        pikachu.DomainEvents.ShouldBe([new PokemonReleased(pikachu.Id.Value, Ash.Value)]);
        pikachu.Release(isLast: false).Value.ShouldBeOfType<NotFoundError>();
        pikachu.GiftTo(PlayerId.New(), isLast: false).Value.ShouldBeOfType<NotFoundError>();
    }

    [Fact]
    public void A_refused_gift_changes_nothing()
    {
        var pikachu = Pikachu();

        pikachu.GiftTo(PlayerId.New(), isLast: true).Value.ShouldBeOfType<ConflictError>().Code.ShouldBe("pokemon.last_one");
        pikachu.GiftTo(Ash, isLast: false).Value.ShouldBeOfType<ValidationError>();

        pikachu.OwnerId.ShouldBe(Ash);
        pikachu.DomainEvents.ShouldBeEmpty();
    }

    private sealed class SureThrow : Random
    {
        public override double NextDouble() => 0;
    }
}
