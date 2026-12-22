using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Hybrid;
using PokemonInHome.Application.Species;
using PokemonInHome.Domain.Players;
using PokemonInHome.Domain.Pokedex;

namespace PokemonInHome.Application.Pokedex;

/// <summary>
/// The Pokédex of a player, cached until the outbox reports a change.
/// A read that runs during the change can store the old value again. The expiry of one minute limits that.
/// </summary>
internal sealed class PokedexCache(DbContext db, SpeciesCatalog catalog, HybridCache cache)
{
    private static readonly HybridCacheEntryOptions OneMinute = new() { Expiration = TimeSpan.FromMinutes(1) };

    public ValueTask<PokedexResponse> GetAsync(PlayerId player, CancellationToken cancellationToken) =>
        cache.GetOrCreateAsync(Key(player), token => Load(player, token), OneMinute, cancellationToken: cancellationToken);

    public ValueTask InvalidateAsync(PlayerId player, CancellationToken cancellationToken) => cache.RemoveAsync(Key(player), cancellationToken);

    private static string Key(PlayerId player) => $"pokedex:{player}";

    private async ValueTask<PokedexResponse> Load(PlayerId player, CancellationToken cancellationToken)
    {
        var entries = await db.Set<PokedexEntry>()
            .Where(entry => entry.PlayerId == player)
            .OrderBy(entry => entry.SpeciesId)
            .Select(entry => new PokedexEntryResponse(entry.SpeciesId.Value, entry.SeenAt, entry.CaughtAt))
            .ToListAsync(cancellationToken);
        var total = (await catalog.ListAsync(cancellationToken)).Length;
        return new PokedexResponse(entries.Count, entries.Count(entry => entry.CaughtAt is not null), total, entries);
    }
}
