using Microsoft.AspNetCore.Http.HttpResults;
using PokemonInHome.Api.Http;
using PokemonInHome.Application.Abstractions.Messaging;
using PokemonInHome.Application.Staff.ListReports;
using PokemonInHome.Domain.Staff;

namespace PokemonInHome.Api.Endpoints.Admin;

internal static class ListReportsEndpoint
{
    public static void Map(IEndpointRouteBuilder admin) => admin
        .MapGet("/reports", Handle)
        .RequireAuthorization(nameof(Permission.HandleReports))
        .WithName("ListReports")
        .WithSummary("Messages with an open report, the oldest first");

    private static async Task<Results<Ok<ReportResponse[]>, ProblemHttpResult>> Handle(
        IQueryHandler<ListReportsQuery, ReportResponse[]> handler, CancellationToken cancellationToken) =>
        (await handler.Handle(new ListReportsQuery(), cancellationToken)).ToOk();
}
