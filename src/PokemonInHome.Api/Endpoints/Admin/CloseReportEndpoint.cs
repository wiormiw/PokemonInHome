using Microsoft.AspNetCore.Http.HttpResults;
using PokemonInHome.Api.Http;
using PokemonInHome.Application.Abstractions.Messaging;
using PokemonInHome.Application.Staff.CloseReport;
using PokemonInHome.Domain.Results;
using PokemonInHome.Domain.Staff;

namespace PokemonInHome.Api.Endpoints.Admin;

internal static class CloseReportEndpoint
{
    public static void Map(IEndpointRouteBuilder admin) => admin
        .MapPost("/reports/{messageId:guid}/close", Handle)
        .RequireAuthorization(nameof(Permission.HandleReports))
        .WithName("CloseReport")
        .WithSummary("Close all open reports about a message")
        .ProducesProblem(StatusCodes.Status404NotFound);

    private static async Task<Results<NoContent, ProblemHttpResult>> Handle(
        Guid messageId, ICommandHandler<CloseReportCommand, Success> handler, CancellationToken cancellationToken) =>
        (await handler.Handle(new CloseReportCommand(messageId), cancellationToken)).ToNoContent();
}
