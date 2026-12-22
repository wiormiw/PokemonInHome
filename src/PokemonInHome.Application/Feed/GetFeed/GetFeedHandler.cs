using Microsoft.EntityFrameworkCore;
using PokemonInHome.Application.Abstractions.Identity;
using PokemonInHome.Application.Abstractions.Messaging;
using PokemonInHome.Application.Common.Paging;
using PokemonInHome.Application.Friends;
using PokemonInHome.Domain.Feed;
using PokemonInHome.Domain.Players;
using PokemonInHome.Domain.Results;

namespace PokemonInHome.Application.Feed.GetFeed;

/// <summary>The news of the player and their friends, newest first.</summary>
internal sealed class GetFeedHandler(DbContext db, ICurrentUser user, FriendCircle circle, TimeProvider clock) : IQueryHandler<GetFeedQuery, PagedResponse<FeedPostResponse>>
{
    /// <summary>Older posts stay in the database. The limit keeps the query small for a trainer with many busy friends.</summary>
    private static readonly TimeSpan Age = TimeSpan.FromDays(30);

    public async Task<Result<PagedResponse<FeedPostResponse>>> Handle(GetFeedQuery query, CancellationToken cancellationToken)
    {
        var known = await circle.OfAsync([user.Id], cancellationToken);
        var oldest = clock.GetUtcNow() - Age;
        var page = db.Set<FeedPost>()
            .Where(post => post.CreatedAt > oldest && (known.Contains(post.PlayerId) || (post.OtherPlayerId != null && known.Contains(post.OtherPlayerId.Value))))
            .OrderByDescending(post => post.Id).Skip((query.Page - 1) * query.PageSize).Take(query.PageSize);
        var items = await (
            from post in page
            join player in db.Set<Player>() on post.PlayerId equals player.Id
            join other in db.Set<Player>() on post.OtherPlayerId equals (PlayerId?)other.Id into others
            from other in others.DefaultIfEmpty()
            orderby post.Id descending
            select new { Post = post, player.Name, OtherName = other == null ? null : other.Name }).AsNoTracking().ToListAsync(cancellationToken);
        return new PagedResponse<FeedPostResponse>(
            [.. items.Select(one => new FeedPostResponse(
                one.Post.Id.Value, one.Post.Kind, one.Name.Value, one.OtherName?.Value,
                one.Post.SpeciesId?.Value, one.Post.OtherSpeciesId?.Value, one.Post.Region, one.Post.CreatedAt, one.Post.IsShiny, one.Post.IsOtherShiny))],
            query.Page, query.PageSize, TotalCount: null);
    }
}
