using PokemonInHome.Domain.Abstractions;
using PokemonInHome.Domain.Players;
using PokemonInHome.Domain.Pokemon;
using PokemonInHome.Domain.Results;

namespace PokemonInHome.Domain.Trades;

/// <summary>One Pokémon for one Pokémon, from the proposer to the recipient.</summary>
public sealed class TradeOffer : AggregateRoot<TradeOfferId>
{
    /// <summary>Open offers that one player can send. Without a limit, one player can fill the list of another.</summary>
    public const int MaxOpen = 20;

    private TradeOffer() { }

    public PlayerId ProposerId { get; private init; }

    public PlayerId RecipientId { get; private init; }

    public OwnedPokemonId OfferedPokemonId { get; private init; }

    public OwnedPokemonId RequestedPokemonId { get; private init; }

    public TradeState State { get; private set; }

    /// <summary>The recipient is the owner of the requested Pokémon.</summary>
    public static Result<TradeOffer> Create(PlayerId proposer, OwnedPokemon offered, OwnedPokemon requested)
    {
        if (offered.OwnerId != proposer) return OwnedPokemonErrors.NotFound(offered.Id);
        if (requested.OwnerId is not { } recipient) return OwnedPokemonErrors.NotFound(requested.Id);
        if (recipient == proposer) return ValidationError.For("requestedPokemonId", "This Pokémon is yours already.");

        var offer = new TradeOffer
        {
            Id = TradeOfferId.New(),
            ProposerId = proposer,
            RecipientId = recipient,
            OfferedPokemonId = offered.Id,
            RequestedPokemonId = requested.Id,
            State = TradeState.Open,
        };
        offer.Raise(new TradeOffered(offer.Id.Value, offer.ProposerId.Value, offer.RecipientId.Value));
        return offer;
    }

    /// <summary>The handlers of the event swap the owners in the same transaction.</summary>
    public Result<Success> Accept(PlayerId by) => Close(by, RecipientId, TradeState.Accepted,
        new TradeAccepted(Id.Value, ProposerId.Value, RecipientId.Value, OfferedPokemonId.Value, RequestedPokemonId.Value));

    public Result<Success> Reject(PlayerId by) => Close(by, RecipientId, TradeState.Rejected,
        new TradeRejected(Id.Value, ProposerId.Value, RecipientId.Value));

    public Result<Success> Cancel(PlayerId by) => Close(by, ProposerId, TradeState.Cancelled,
        new TradeCancelled(Id.Value, ProposerId.Value, RecipientId.Value));

    /// <summary>One of its Pokémon went to a different trade.</summary>
    public void CancelAsConflicting() => Cancel(ProposerId);

    private Result<Success> Close(PlayerId by, PlayerId allowed, TradeState state, IDomainEvent domainEvent)
    {
        if (State != TradeState.Open) return TradeErrors.NotOpen;
        if (by != allowed) return TradeErrors.NotAllowed;

        State = state;
        Raise(domainEvent);
        return Success.Value;
    }
}
