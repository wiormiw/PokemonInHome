using Microsoft.EntityFrameworkCore;
using PokemonInHome.Application.Abstractions.Messaging;
using PokemonInHome.Application.Species;
using PokemonInHome.Domain.Results;
using PokemonInHome.Domain.Sightings;

namespace PokemonInHome.Application.Sightings.GetStatistics;

/// <summary>Not cached: it reads at most 386 small rows.</summary>
internal sealed class GetStatisticsHandler(DbContext db, SpeciesCatalog catalog) : IQueryHandler<GetStatisticsQuery, StatisticsResponse>
{
    public async Task<Result<StatisticsResponse>> Handle(GetStatisticsQuery query, CancellationToken cancellationToken)
    {
        var species = await catalog.ListAsync(cancellationToken);
        var counts = await db.Set<SightingCount>().ToDictionaryAsync(one => one.SpeciesId.Value, one => one.Count, cancellationToken);
        var total = counts.Values.Sum();
        return new StatisticsResponse(total, [.. species.Select(one =>
        {
            var count = counts.GetValueOrDefault(one.Id);
            return new SpeciesSightingsResponse(one.Id, count, RarityRules.Of(count, total, species.Length).ToString());
        })]);
    }
}
