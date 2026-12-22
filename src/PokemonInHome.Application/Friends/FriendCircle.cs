using Microsoft.EntityFrameworkCore;
using PokemonInHome.Domain.Players;

namespace PokemonInHome.Application.Friends;

/// <summary>Who sees the news of a player.</summary>
internal sealed class FriendCircle(DbContext db)
{
    /// <summary>The players and all their friends, without doubles.</summary>
    public async Task<PlayerId[]> OfAsync(PlayerId[] players, CancellationToken cancellationToken)
    {
        var pairs = await db.Set<Friendship>()
            .Where(friendship => friendship.AcceptedAt != null && (players.Contains(friendship.FirstId) || players.Contains(friendship.SecondId)))
            .Select(friendship => new { friendship.FirstId, friendship.SecondId })
            .ToListAsync(cancellationToken);
        return [.. pairs.SelectMany(pair => new[] { pair.FirstId, pair.SecondId }).Concat(players).Distinct()];
    }
}
