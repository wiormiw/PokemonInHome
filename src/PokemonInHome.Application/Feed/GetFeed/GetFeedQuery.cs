using PokemonInHome.Application.Abstractions.Messaging;
using PokemonInHome.Application.Common.Paging;

namespace PokemonInHome.Application.Feed.GetFeed;

public sealed record GetFeedQuery(int Page, int PageSize) : IQuery<PagedResponse<FeedPostResponse>>;
