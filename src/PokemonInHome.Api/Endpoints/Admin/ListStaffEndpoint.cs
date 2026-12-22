using Microsoft.AspNetCore.Http.HttpResults;
using PokemonInHome.Api.Http;
using PokemonInHome.Application.Abstractions.Messaging;
using PokemonInHome.Application.Staff;
using PokemonInHome.Application.Staff.ListStaff;
using PokemonInHome.Domain.Staff;

namespace PokemonInHome.Api.Endpoints.Admin;

internal static class ListStaffEndpoint
{
    public static void Map(IEndpointRouteBuilder admin) => admin
        .MapGet("/staff", Handle)
        .RequireAuthorization(nameof(Permission.ManageStaff))
        .WithName("ListStaff")
        .WithSummary("All accounts of the staff");

    private static async Task<Results<Ok<StaffResponse[]>, ProblemHttpResult>> Handle(
        IQueryHandler<ListStaffQuery, StaffResponse[]> handler, CancellationToken cancellationToken) =>
        (await handler.Handle(new ListStaffQuery(), cancellationToken)).ToOk();
}
