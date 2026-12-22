using Microsoft.EntityFrameworkCore;
using PokemonInHome.Domain.Players;

namespace PokemonInHome.Application.Friends;

internal static class FriendLookup
{
    public static Task<Friendship?> FindFriendshipAsync(this DbContext db, PlayerId one, PlayerId other, CancellationToken cancellationToken)
    {
        var (first, second) = Friendship.PairOf(one, other);
        return db.Set<Friendship>().SingleOrDefaultAsync(friendship => friendship.FirstId == first && friendship.SecondId == second, cancellationToken);
    }

    /// <summary>Also true for the player themself: the rules of a trade, a gift and a battle have a better answer for that.</summary>
    public static async Task<bool> AreFriendsAsync(this DbContext db, PlayerId one, PlayerId other, CancellationToken cancellationToken)
    {
        var (first, second) = Friendship.PairOf(one, other);
        return one == other || await db.Set<Friendship>().AnyAsync(
            friendship => friendship.FirstId == first && friendship.SecondId == second && friendship.AcceptedAt != null, cancellationToken);
    }
}
