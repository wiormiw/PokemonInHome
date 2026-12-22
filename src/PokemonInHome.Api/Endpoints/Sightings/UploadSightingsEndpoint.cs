using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using PokemonInHome.Api.Hosting;
using PokemonInHome.Api.Http;
using PokemonInHome.Application.Abstractions.Messaging;
using PokemonInHome.Application.Common;
using PokemonInHome.Application.Sightings.UploadSightings;

namespace PokemonInHome.Api.Endpoints.Sightings;

internal static class UploadSightingsEndpoint
{
    /// <summary>2 GB, about 40 million rows.</summary>
    private const long MaxBytes = 2L << 30;

    public static void Map(IEndpointRouteBuilder sightings) => sightings
        .MapPost("/imports", Handle)
        .RequireAuthorization(AuthHosting.ImporterPolicy)
        .WithMetadata(new RequestSizeLimitAttribute(MaxBytes))
        .WithName("UploadSightings")
        .WithSummary("Import a CSV file of sightings: species,latitude,longitude,seen_at. The work continues after the answer; Location shows its progress.")
        .Accepts<Stream>("text/csv")
        .ProducesValidationProblem()
        .ProducesProblem(StatusCodes.Status403Forbidden)
        .ProducesProblem(StatusCodes.Status409Conflict)
        // An upload takes as long as it takes. Kestrel still ends a client that sends almost nothing.
        .DisableRequestTimeout();

    private static async Task<Results<Accepted<IdResponse>, ProblemHttpResult>> Handle(
        HttpRequest request, ICommandHandler<UploadSightingsCommand, IdResponse> handler, CancellationToken cancellationToken) =>
        (await handler.Handle(new UploadSightingsCommand(request.Body), cancellationToken)).ToAccepted(import => $"/api/sightings/imports/{import.Id}");
}
