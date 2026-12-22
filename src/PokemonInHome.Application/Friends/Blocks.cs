using Microsoft.EntityFrameworkCore;
using PokemonInHome.Domain.Players;

namespace PokemonInHome.Application.Friends;

internal static class Blocks
{
    /// <summary>Whom this player blocked.</summary>
    public static IQueryable<PlayerBlock> BlocksOf(this DbContext db, PlayerId player) => db.Set<PlayerBlock>().Where(block => block.PlayerId == player);
}
