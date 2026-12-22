using Microsoft.AspNetCore.Http.HttpResults;
using PokemonInHome.Api.Http;
using PokemonInHome.Application.Abstractions.Messaging;
using PokemonInHome.Application.Sightings.GetStatistics;

namespace PokemonInHome.Api.Endpoints.Sightings;

internal static class GetStatisticsEndpoint
{
    public static void Map(IEndpointRouteBuilder sightings) => sightings
        .MapGet("/", Handle)
        .WithName("GetSightingStatistics")
        .WithSummary("How often each species was seen, and how rare that makes it");

    private static async Task<Results<Ok<StatisticsResponse>, ProblemHttpResult>> Handle(
        IQueryHandler<GetStatisticsQuery, StatisticsResponse> handler, CancellationToken cancellationToken) =>
        (await handler.Handle(new GetStatisticsQuery(), cancellationToken)).ToOk();
}
