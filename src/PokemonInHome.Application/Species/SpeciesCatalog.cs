using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Hybrid;
using PokemonInHome.Domain.Battles;
using PokemonInHome.Domain.Species;

namespace PokemonInHome.Application.Species;

/// <summary>All species in Pokédex order, from the cache. They change only with a deploy, which clears the cache at startup.</summary>
internal sealed class SpeciesCatalog(DbContext db, HybridCache cache)
{
    public const string CacheKey = "species:all:3";

    private static readonly HybridCacheEntryOptions OneDay = new() { Expiration = TimeSpan.FromDays(1) };

    public ValueTask<SpeciesResponse[]> ListAsync(CancellationToken cancellationToken) =>
        cache.GetOrCreateAsync(CacheKey, db, Load, OneDay, cancellationToken: cancellationToken);

    private static async ValueTask<SpeciesResponse[]> Load(DbContext db, CancellationToken cancellationToken) =>
        await db.Set<PokemonSpecies>()
            .OrderBy(species => species.Id)
            .Select(species => new SpeciesResponse(
                species.Id.Value, species.Name, species.Type1.ToString(), species.Type2 == null ? null : species.Type2.ToString(),
                species.Hp, species.Attack, species.Defense, species.SpecialAttack, species.SpecialDefense, species.Speed, species.CaptureRate,
                RegionRules.Of(species.Id), species.Place,
                MoveRules.TypeOf(BattleAction.Cover, species.Type1, species.Type2).ToString()))
            .ToArrayAsync(cancellationToken);
}
