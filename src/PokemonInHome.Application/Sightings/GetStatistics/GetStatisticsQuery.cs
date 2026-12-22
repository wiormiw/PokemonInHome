using PokemonInHome.Application.Abstractions.Messaging;

namespace PokemonInHome.Application.Sightings.GetStatistics;

public sealed record GetStatisticsQuery : IQuery<StatisticsResponse>;
