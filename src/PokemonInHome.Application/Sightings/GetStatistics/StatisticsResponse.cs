namespace PokemonInHome.Application.Sightings.GetStatistics;

public sealed record StatisticsResponse(long Total, IReadOnlyList<SpeciesSightingsResponse> Species);
