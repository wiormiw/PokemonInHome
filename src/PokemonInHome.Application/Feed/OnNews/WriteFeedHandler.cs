using Microsoft.EntityFrameworkCore;
using PokemonInHome.Application.Events;
using PokemonInHome.Application.Species;
using PokemonInHome.Domain.Battles;
using PokemonInHome.Domain.Encounters;
using PokemonInHome.Domain.Feed;
using PokemonInHome.Domain.Players;
using PokemonInHome.Domain.Pokemon;
using PokemonInHome.Domain.Species;
using PokemonInHome.Domain.Trades;

namespace PokemonInHome.Application.Feed.OnNews;

/// <summary>Writes the news in the same transaction, so the feed never shows something that did not happen.</summary>
internal sealed class WriteFeedHandler(DbContext db, SpeciesCatalog catalog)
    : IInTransactionHandler<TradeAccepted>, IInTransactionHandler<PokemonGifted>, IInTransactionHandler<BattleChanged>,
        IInTransactionHandler<PokemonCaught>, IInTransactionHandler<RegionOpened>
{
    public async Task Handle(TradeAccepted domainEvent, CancellationToken cancellationToken)
    {
        var offered = await db.FindAsync<OwnedPokemon>([new OwnedPokemonId(domainEvent.OfferedPokemonId)], cancellationToken);
        var requested = await db.FindAsync<OwnedPokemon>([new OwnedPokemonId(domainEvent.RequestedPokemonId)], cancellationToken);
        db.Add(FeedPost.Create(
            FeedKind.Trade, new PlayerId(domainEvent.ProposerId), new PlayerId(domainEvent.RecipientId), offered!.SpeciesId, requested!.SpeciesId));
    }

    public Task Handle(PokemonGifted domainEvent, CancellationToken cancellationToken)
    {
        db.Add(FeedPost.Create(
            FeedKind.Gift, new PlayerId(domainEvent.GiverId), new PlayerId(domainEvent.RecipientId), new SpeciesId(domainEvent.SpeciesId)));
        return Task.CompletedTask;
    }

    public async Task Handle(BattleChanged domainEvent, CancellationToken cancellationToken)
    {
        var battle = await db.FindAsync<Battle>([new BattleId(domainEvent.BattleId)], cancellationToken);
        if (battle!.State != BattleState.Finished) return;
        var winner = battle.WinnerId ?? battle.ChallengerId;
        db.Add(FeedPost.Create(
            battle.WinnerId is null ? FeedKind.BattleDrawn : FeedKind.BattleWon,
            winner, winner == battle.ChallengerId ? battle.OpponentId : battle.ChallengerId));
    }

    public async Task Handle(PokemonCaught domainEvent, CancellationToken cancellationToken)
    {
        var species = (await catalog.ListAsync(cancellationToken)).First(one => one.Id == domainEvent.SpeciesId);
        if (species.Place is null) db.Add(FeedPost.Create(FeedKind.LegendCaught, new PlayerId(domainEvent.PlayerId), species: new SpeciesId(species.Id)));
    }

    public Task Handle(RegionOpened domainEvent, CancellationToken cancellationToken)
    {
        db.Add(FeedPost.Create(FeedKind.RegionOpened, new PlayerId(domainEvent.PlayerId), region: domainEvent.Region));
        return Task.CompletedTask;
    }
}
