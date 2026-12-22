using Microsoft.AspNetCore.Http.HttpResults;
using PokemonInHome.Api.Http;
using PokemonInHome.Application.Abstractions.Messaging;
using PokemonInHome.Application.Sightings.GetImport;

namespace PokemonInHome.Api.Endpoints.Sightings;

internal static class GetImportEndpoint
{
    public static void Map(IEndpointRouteBuilder sightings) => sightings
        .MapGet("/imports/{id:guid}", Handle)
        .WithName("GetSightingImport")
        .WithSummary("The progress of my import")
        .ProducesProblem(StatusCodes.Status404NotFound);

    private static async Task<Results<Ok<ImportResponse>, ProblemHttpResult>> Handle(
        Guid id, IQueryHandler<GetImportQuery, ImportResponse> handler, CancellationToken cancellationToken) =>
        (await handler.Handle(new GetImportQuery(id), cancellationToken)).ToOk();
}
