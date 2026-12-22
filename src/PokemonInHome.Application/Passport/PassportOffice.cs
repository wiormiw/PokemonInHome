using Microsoft.EntityFrameworkCore;
using PokemonInHome.Application.Pokedex;
using PokemonInHome.Application.Species;
using PokemonInHome.Domain.Players;
using PokemonInHome.Domain.Species;

namespace PokemonInHome.Application.Passport;

internal sealed class PassportOffice(DbContext db, SpeciesCatalog catalog)
{
    /// <summary>True when each open region is more than half caught, and there is another region. A catch never goes away, so this is never lost.</summary>
    public async Task<bool> CanOpenRegionAsync(Player player, CancellationToken cancellationToken)
    {
        var species = await catalog.ListAsync(cancellationToken);
        var caught = await db.CaughtSpeciesAsync(player.Id, cancellationToken);
        return player.OpenRegions.Count < Enum.GetValues<Region>().Length && player.OpenRegions.All(region =>
        {
            var local = species.Where(one => one.Region == region).ToList();
            return RegionRules.IsDone(local.Count(one => caught.Contains(one.Id)), local.Count);
        });
    }
}
