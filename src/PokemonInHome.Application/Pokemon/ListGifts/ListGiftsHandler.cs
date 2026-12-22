using Microsoft.EntityFrameworkCore;
using PokemonInHome.Application.Abstractions.Identity;
using PokemonInHome.Application.Abstractions.Messaging;
using PokemonInHome.Domain.Feed;
using PokemonInHome.Domain.Players;
using PokemonInHome.Domain.Results;

namespace PokemonInHome.Application.Pokemon.ListGifts;

/// <summary>Reads the news about me. The feed has the same posts, but there the news of busy friends pushes a gift off the first page.</summary>
internal sealed class ListGiftsHandler(DbContext db, ICurrentUser user, TimeProvider clock) : IQueryHandler<ListGiftsQuery, GiftResponse[]>
{
    // shortcut: a player sees the last 20 gifts of 30 days, add paging when somebody gets more
    private const int Max = 20;
    private static readonly TimeSpan Age = TimeSpan.FromDays(30);

    public async Task<Result<GiftResponse[]>> Handle(ListGiftsQuery query, CancellationToken cancellationToken)
    {
        var oldest = clock.GetUtcNow() - Age;
        return await (
            from post in db.Set<FeedPost>()
            where post.OtherPlayerId == user.Id && post.CreatedAt > oldest && post.Kind == FeedKind.Gift
            join giver in db.Set<Player>() on post.PlayerId equals giver.Id
            orderby post.CreatedAt descending, post.Id descending
            select new GiftResponse(post.Id.Value, giver.Name.Value, post.SpeciesId!.Value.Value, post.IsShiny, post.CreatedAt)).Take(Max).ToArrayAsync(cancellationToken);
    }
}
