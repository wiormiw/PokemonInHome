using Microsoft.EntityFrameworkCore;
using PokemonInHome.Domain.Players;

namespace PokemonInHome.Application.Accounts;

internal static class PlayerLookup
{
    /// <summary>Finds a player by trainer name, without case. A text that is not a valid name finds nobody.</summary>
    public static async Task<Player?> FindPlayerAsync(this DbContext db, string trainerName, CancellationToken cancellationToken) =>
        TrainerName.Create(trainerName).Value is TrainerName name
            ? await db.Set<Player>().AsNoTracking().SingleOrDefaultAsync(player => player.NormalizedName == name.Normalized && player.LeftAt == null, cancellationToken)
            : null;
}
