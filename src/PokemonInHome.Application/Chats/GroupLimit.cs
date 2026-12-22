using Microsoft.EntityFrameworkCore;
using PokemonInHome.Domain.Chats;
using PokemonInHome.Domain.Players;

namespace PokemonInHome.Application.Chats;

internal static class GroupLimit
{
    // shortcut: parallel requests can pass this limit by a few, add a lock on the player if that ever matters
    public static async Task<bool> HasMaxGroupsAsync(this DbContext db, PlayerId player, CancellationToken cancellationToken) =>
        await db.Set<ChatGroup>().CountAsync(group => group.Members.Contains(player), cancellationToken) >= ChatGroup.MaxPerPlayer;
}
