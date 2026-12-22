using Microsoft.EntityFrameworkCore;
using PokemonInHome.Application.Pokedex;
using PokemonInHome.Application.Species;
using PokemonInHome.Domain.Encounters;
using PokemonInHome.Domain.Players;
using PokemonInHome.Domain.Species;

namespace PokemonInHome.Application.Encounters;

/// <summary>
/// Decides if a legendary Pokémon is near. Nothing is saved for it: the answer comes from the Pokédex and from the last meetings.
/// Different species earn the chance, and then only luck brings a legend. It can take very long.
/// </summary>
internal sealed class LegendWatch(DbContext db, SpeciesCatalog catalog)
{
    /// <summary>The legends that can appear now. Empty: none is near.</summary>
    public async Task<SpeciesResponse[]> NearAsync(PlayerId player, Region region, CancellationToken cancellationToken)
    {
        var all = await catalog.ListAsync(cancellationToken);
        var species = all.Where(one => one.Region == region).ToLookup(one => one.Place is null);
        var (legends, common) = (species[true].ToArray(), species[false].ToArray());
        var caught = await db.CaughtSpeciesAsync(player, cancellationToken);
        var missing = legends.Where(one => !caught.Contains(one.Id)).ToArray();
        var earned = RegionRules.EarnedLegends(common.Count(one => caught.Contains(one.Id)), common.Length, legends.Length);
        var waiting = earned - (legends.Length - missing.Length);
        if (waiting <= 0) return [];

        var last = await db.Set<Encounter>()
            .Where(one => one.PlayerId == player)
            .OrderByDescending(one => one.StartedAt)
            .Select(one => new { one.Id, one.SpeciesId })
            .Take(EncounterRules.LegendStay)
            .ToListAsync(cancellationToken);
        var everyLegend = all.Where(one => one.Place is null).Select(one => one.Id).ToHashSet();
        // One that was met is gone, together with the luck that brought it.
        return last.TakeWhile(one => !everyLegend.Contains(one.SpeciesId.Value)).Any(one => one.Id.Luck < EncounterRules.LegendChance(waiting)) ? missing : [];
    }
}
