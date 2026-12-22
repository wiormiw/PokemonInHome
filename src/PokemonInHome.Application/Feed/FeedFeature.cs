using PokemonInHome.Application.Common.Paging;
using PokemonInHome.Application.Events;
using PokemonInHome.Application.Feed.GetFeed;
using PokemonInHome.Application.Feed.OnNews;
using PokemonInHome.Application.Pipeline;
using PokemonInHome.Domain.Battles;
using PokemonInHome.Domain.Encounters;
using PokemonInHome.Domain.Feed;
using PokemonInHome.Domain.Players;
using PokemonInHome.Domain.Pokemon;
using PokemonInHome.Domain.Trades;

namespace PokemonInHome.Application.Feed;

internal static class FeedFeature
{
    public static void AddServices(IServiceCollection services)
    {
        services.AddValidator<GetFeedQuery, GetFeedQueryValidator>();
        services.AddQuery<GetFeedQuery, PagedResponse<FeedPostResponse>, GetFeedHandler>();
        services.AddInTransactionHandler<TradeAccepted, WriteFeedHandler>();
        services.AddInTransactionHandler<PokemonGifted, WriteFeedHandler>();
        services.AddInTransactionHandler<BattleChanged, WriteFeedHandler>();
        services.AddInTransactionHandler<PokemonCaught, WriteFeedHandler>();
        services.AddInTransactionHandler<RegionOpened, WriteFeedHandler>();
        services.AddOutboxHandler<FeedPosted, NotifyFeedHandler>();
    }
}
