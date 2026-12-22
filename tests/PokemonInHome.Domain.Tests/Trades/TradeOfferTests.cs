using PokemonInHome.Domain.Encounters;
using PokemonInHome.Domain.Players;
using PokemonInHome.Domain.Pokemon;
using PokemonInHome.Domain.Results;
using PokemonInHome.Domain.Species;
using PokemonInHome.Domain.Trades;

namespace PokemonInHome.Domain.Tests.Trades;

public sealed class TradeOfferTests
{
    private static readonly PlayerId Ash = PlayerId.New();
    private static readonly PlayerId Misty = PlayerId.New();

    private static OwnedPokemon PokemonOf(PlayerId owner)
    {
        var now = DateTimeOffset.UnixEpoch;
        var encounter = Encounter.Start(owner, new SpeciesId(25), 5, new Ivs(0, 0, 0, 0, 0, 0), now);
        encounter.Throw(255, new SureThrow(), now);
        return OwnedPokemon.FromEncounter(encounter, now);
    }

    private static TradeOffer Offer() => TradeOffer.Create(Ash, PokemonOf(Ash), PokemonOf(Misty)).Value.ShouldBeOfType<TradeOffer>();

    private static string? CodeOf(Result<Success> result) => (result.Value as Error)?.Code;

    [Fact]
    public void An_offer_goes_to_the_owner_of_the_requested_pokemon()
    {
        var offer = Offer();

        (offer.ProposerId, offer.RecipientId, offer.State).ShouldBe((Ash, Misty, TradeState.Open));
        offer.DomainEvents.ShouldBe([new TradeOffered(offer.Id.Value, Ash.Value, Misty.Value)]);
    }

    [Fact]
    public void Only_the_recipient_accepts_or_rejects()
    {
        CodeOf(Offer().Accept(Ash)).ShouldBe("trade.not_allowed");
        CodeOf(Offer().Reject(Ash)).ShouldBe("trade.not_allowed");

        var accepted = Offer();
        CodeOf(accepted.Accept(Misty)).ShouldBeNull();
        accepted.State.ShouldBe(TradeState.Accepted);
        accepted.DomainEvents[^1].ShouldBe(new TradeAccepted(
            accepted.Id.Value, Ash.Value, Misty.Value, accepted.OfferedPokemonId.Value, accepted.RequestedPokemonId.Value));

        var rejected = Offer();
        CodeOf(rejected.Reject(Misty)).ShouldBeNull();
        rejected.DomainEvents[^1].ShouldBe(new TradeRejected(rejected.Id.Value, Ash.Value, Misty.Value));
    }

    [Fact]
    public void Only_the_proposer_cancels()
    {
        CodeOf(Offer().Cancel(Misty)).ShouldBe("trade.not_allowed");

        var cancelled = Offer();
        CodeOf(cancelled.Cancel(Ash)).ShouldBeNull();
        cancelled.DomainEvents[^1].ShouldBe(new TradeCancelled(cancelled.Id.Value, Ash.Value, Misty.Value));
    }

    [Fact]
    public void A_closed_offer_cannot_change()
    {
        var offer = Offer();
        offer.Cancel(Ash);

        CodeOf(offer.Accept(Misty)).ShouldBe("trade.not_open");
        CodeOf(offer.Reject(Misty)).ShouldBe("trade.not_open");
        CodeOf(offer.Cancel(Ash)).ShouldBe("trade.not_open");
    }

    [Fact]
    public void Offering_a_pokemon_of_somebody_else_is_refused() =>
        TradeOffer.Create(Ash, PokemonOf(Misty), PokemonOf(Misty)).Value.ShouldBeOfType<NotFoundError>().Code.ShouldBe("pokemon.not_found");

    [Fact]
    public void Requesting_my_own_pokemon_is_refused() =>
        TradeOffer.Create(Ash, PokemonOf(Ash), PokemonOf(Ash)).Value.ShouldBeOfType<ValidationError>().Errors.Keys.ShouldBe(["requestedPokemonId"]);

    private sealed class SureThrow : Random
    {
        public override double NextDouble() => 0;
    }
}
