using Microsoft.AspNetCore.Http.HttpResults;
using PokemonInHome.Api.Contracts;
using PokemonInHome.Api.Http;
using PokemonInHome.Application.Abstractions.Messaging;
using PokemonInHome.Application.Common.Paging;
using PokemonInHome.Application.Feed.GetFeed;

namespace PokemonInHome.Api.Endpoints.Feed;

internal static class GetFeedEndpoint
{
    public static void Map(IEndpointRouteBuilder api) => api
        .MapGet("/feed", Handle)
        .WithTags("Feed")
        .WithName("GetFeed")
        .WithSummary("The news of me and my friends from the last 30 days, newest first")
        .ProducesValidationProblem();

    private static async Task<Results<Ok<PagedResponse<FeedPostResponse>>, ProblemHttpResult>> Handle(
        [AsParameters] PageRequest page, IQueryHandler<GetFeedQuery, PagedResponse<FeedPostResponse>> handler, CancellationToken cancellationToken) =>
        (await handler.Handle(new GetFeedQuery(page.Page, page.PageSize), cancellationToken)).ToOk();
}
