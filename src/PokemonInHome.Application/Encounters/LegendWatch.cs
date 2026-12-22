using Microsoft.EntityFrameworkCore;
using PokemonInHome.Application.Pokedex;
using PokemonInHome.Application.Species;
using PokemonInHome.Domain.Encounters;
using PokemonInHome.Domain.Players;
using PokemonInHome.Domain.Species;

namespace PokemonInHome.Application.Encounters;

/// <summary>
/// Decides if a legendary Pokémon is near. Nothing is saved for it: the answer comes from the Pokédex and from the last meeting.
/// A legend is earned with different species, not with luck, and one that got away comes back.
/// </summary>
internal sealed class LegendWatch(DbContext db, SpeciesCatalog catalog, TimeProvider clock)
{
    /// <summary>The legends that can appear now. Empty: none is near.</summary>
    public async Task<SpeciesResponse[]> NearAsync(PlayerId player, Region region, CancellationToken cancellationToken)
    {
        var species = (await catalog.ListAsync(cancellationToken)).Where(one => one.Region == region).ToLookup(one => one.Place is null);
        var (legends, common) = (species[true].ToArray(), species[false].ToArray());
        var caught = await db.CaughtSpeciesAsync(player, cancellationToken);
        var missing = legends.Where(one => !caught.Contains(one.Id)).ToArray();
        var earned = RegionRules.EarnedLegends(common.Count(one => caught.Contains(one.Id)), common.Length, legends.Length);
        if (earned <= legends.Length - missing.Length) return [];

        var restStart = clock.GetUtcNow() - EncounterRules.LegendRest;
        var ids = legends.Select(one => new SpeciesId(one.Id)).ToArray();
        return await db.Set<Encounter>().AnyAsync(
            one => one.PlayerId == player && one.StartedAt > restStart && ids.Contains(one.SpeciesId), cancellationToken) ? [] : missing;
    }
}
