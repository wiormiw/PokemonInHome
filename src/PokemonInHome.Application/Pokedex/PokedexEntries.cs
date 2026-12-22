using Microsoft.EntityFrameworkCore;
using PokemonInHome.Domain.Players;
using PokemonInHome.Domain.Pokedex;
using PokemonInHome.Domain.Species;

namespace PokemonInHome.Application.Pokedex;

internal static class PokedexEntries
{
    /// <summary>Marks the species caught. A traded Pokémon can be the first of its species that the player sees.</summary>
    public static async Task<HashSet<int>> CaughtSpeciesAsync(this DbContext db, PlayerId player, CancellationToken cancellationToken) =>
        await db.Set<PokedexEntry>().Where(entry => entry.PlayerId == player && entry.CaughtAt != null)
            .Select(entry => entry.SpeciesId.Value).ToHashSetAsync(cancellationToken);

    public static async Task MarkCaughtAsync(this DbContext db, PlayerId player, SpeciesId species, bool isShiny, DateTimeOffset now, CancellationToken cancellationToken)
    {
        var entry = await db.Set<PokedexEntry>().SingleOrDefaultAsync(one => one.PlayerId == player && one.SpeciesId == species, cancellationToken);
        if (entry is null) db.Add(entry = PokedexEntry.See(player, species, now));
        entry.MarkCaught(now, isShiny);
    }
}
