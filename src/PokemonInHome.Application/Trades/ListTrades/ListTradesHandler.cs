using Microsoft.EntityFrameworkCore;
using PokemonInHome.Application.Abstractions.Identity;
using PokemonInHome.Application.Abstractions.Messaging;
using PokemonInHome.Application.Pokemon;
using PokemonInHome.Domain.Players;
using PokemonInHome.Domain.Pokemon;
using PokemonInHome.Domain.Results;
using PokemonInHome.Domain.Trades;

namespace PokemonInHome.Application.Trades.ListTrades;

internal sealed class ListTradesHandler(DbContext db, ICurrentUser user) : IQueryHandler<ListTradesQuery, TradesResponse>
{
    // shortcut: a player sees at most 100 open trades, add paging when somebody has more
    private const int MaxOpen = 100;
    private const int MaxClosed = 20;

    public async Task<Result<TradesResponse>> Handle(ListTradesQuery query, CancellationToken cancellationToken)
    {
        var mine = db.Set<TradeOffer>().Where(trade => trade.ProposerId == user.Id || trade.RecipientId == user.Id);
        var open = mine.Where(trade => trade.State == TradeState.Open).OrderByDescending(trade => trade.CreatedAt).Take(MaxOpen);
        // The last change of a closed trade is the moment when it closed.
        var closed = mine.Where(trade => trade.State != TradeState.Open).OrderByDescending(trade => trade.UpdatedAt).Take(MaxClosed);
        return new TradesResponse(await ReadAsync(open, cancellationToken), await ReadAsync(closed, cancellationToken));
    }

    private Task<List<TradeResponse>> ReadAsync(IQueryable<TradeOffer> trades, CancellationToken cancellationToken) => (
        from trade in trades
        join proposer in db.Set<Player>() on trade.ProposerId equals proposer.Id
        join recipient in db.Set<Player>() on trade.RecipientId equals recipient.Id
        join offered in db.Set<OwnedPokemon>() on trade.OfferedPokemonId equals offered.Id
        join requested in db.Set<OwnedPokemon>() on trade.RequestedPokemonId equals requested.Id
        orderby trade.UpdatedAt ?? trade.CreatedAt descending
        select new TradeResponse(
            trade.Id.Value, proposer.Name.Value, recipient.Name.Value, trade.State.ToString(),
            new TradePokemonResponse(offered.Id.Value, offered.SpeciesId.Value, offered.Nickname == null ? null : offered.Nickname.Value, offered.Level,
                new IvsResponse(offered.Ivs.Hp, offered.Ivs.Attack, offered.Ivs.Defense, offered.Ivs.SpecialAttack, offered.Ivs.SpecialDefense, offered.Ivs.Speed), offered.IsShiny),
            new TradePokemonResponse(requested.Id.Value, requested.SpeciesId.Value, requested.Nickname == null ? null : requested.Nickname.Value, requested.Level,
                new IvsResponse(requested.Ivs.Hp, requested.Ivs.Attack, requested.Ivs.Defense, requested.Ivs.SpecialAttack, requested.Ivs.SpecialDefense, requested.Ivs.Speed), requested.IsShiny),
            trade.CreatedAt)).ToListAsync(cancellationToken);
}
