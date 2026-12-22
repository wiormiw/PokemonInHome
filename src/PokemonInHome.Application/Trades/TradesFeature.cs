using PokemonInHome.Application.Common;
using PokemonInHome.Application.Events;
using PokemonInHome.Application.Pipeline;
using PokemonInHome.Application.Trades.AcceptTrade;
using PokemonInHome.Application.Trades.CancelTrade;
using PokemonInHome.Application.Trades.ListTrades;
using PokemonInHome.Application.Trades.OfferTrade;
using PokemonInHome.Application.Trades.OnPokemonMoved;
using PokemonInHome.Application.Trades.OnTradeAccepted;
using PokemonInHome.Application.Trades.OnTradeChanged;
using PokemonInHome.Application.Trades.RejectTrade;
using PokemonInHome.Domain.Pokemon;
using PokemonInHome.Domain.Results;
using PokemonInHome.Domain.Trades;

namespace PokemonInHome.Application.Trades;

internal static class TradesFeature
{
    public static void AddServices(IServiceCollection services)
    {
        services.AddCommand<OfferTradeCommand, IdResponse, OfferTradeHandler>();
        services.AddCommand<AcceptTradeCommand, Success, AcceptTradeHandler>();
        services.AddCommand<RejectTradeCommand, Success, RejectTradeHandler>();
        services.AddCommand<CancelTradeCommand, Success, CancelTradeHandler>();
        services.AddQuery<ListTradesQuery, TradesResponse, ListTradesHandler>();

        // The swap is first: it checks the owners.
        services.AddInTransactionHandler<TradeAccepted, SwapOwnersHandler>();
        services.AddInTransactionHandler<TradeAccepted, MarkTradedSpeciesCaughtHandler>();
        services.AddInTransactionHandler<TradeAccepted, CancelConflictingOffersHandler>();
        services.AddInTransactionHandler<PokemonGifted, CancelConflictingOffersHandler>();
        services.AddInTransactionHandler<PokemonReleased, CancelConflictingOffersHandler>();

        services.AddOutboxHandler<TradeOffered, NotifyTradeHandler>();
        services.AddOutboxHandler<TradeAccepted, NotifyTradeHandler>();
        services.AddOutboxHandler<TradeRejected, NotifyTradeHandler>();
        services.AddOutboxHandler<TradeCancelled, NotifyTradeHandler>();
    }
}
