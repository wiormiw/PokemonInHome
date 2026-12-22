using Microsoft.EntityFrameworkCore;
using PokemonInHome.Domain.Players;

namespace PokemonInHome.Application.Friends;

internal static class OnlinePlayers
{
    /// <summary>The connections that are alive. A player with one of them has the game open.</summary>
    public static IQueryable<PlayerConnection> LiveConnections(this DbContext db, DateTimeOffset now)
    {
        var oldest = now - PlayerConnection.Lifetime;
        return db.Set<PlayerConnection>().Where(connection => connection.SeenAt > oldest);
    }
}
