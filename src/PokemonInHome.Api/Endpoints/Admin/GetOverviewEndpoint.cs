using Microsoft.AspNetCore.Http.HttpResults;
using PokemonInHome.Api.Http;
using PokemonInHome.Application.Abstractions.Messaging;
using PokemonInHome.Application.Staff.GetOverview;
using PokemonInHome.Domain.Staff;

namespace PokemonInHome.Api.Endpoints.Admin;

internal static class GetOverviewEndpoint
{
    public static void Map(IEndpointRouteBuilder admin) => admin
        .MapGet("/overview", Handle)
        .RequireAuthorization(nameof(Permission.HandleReports))
        .WithName("GetOverview")
        .WithSummary("How the game is doing, in four numbers");

    private static async Task<Results<Ok<OverviewResponse>, ProblemHttpResult>> Handle(
        IQueryHandler<GetOverviewQuery, OverviewResponse> handler, CancellationToken cancellationToken) =>
        (await handler.Handle(new GetOverviewQuery(), cancellationToken)).ToOk();
}
