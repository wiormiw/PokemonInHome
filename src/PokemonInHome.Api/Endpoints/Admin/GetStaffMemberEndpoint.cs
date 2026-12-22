using Microsoft.AspNetCore.Http.HttpResults;
using PokemonInHome.Api.Http;
using PokemonInHome.Application.Abstractions.Messaging;
using PokemonInHome.Application.Staff.GetStaffMember;
using PokemonInHome.Domain.Staff;

namespace PokemonInHome.Api.Endpoints.Admin;

internal static class GetStaffMemberEndpoint
{
    public static void Map(IEndpointRouteBuilder admin) => admin
        .MapGet("/me", Handle)
        .RequireAuthorization(nameof(Permission.HandleReports))
        .WithName("GetStaffMember")
        .WithSummary("The signed-in member of the staff, with their permissions");

    private static async Task<Results<Ok<StaffMemberResponse>, ProblemHttpResult>> Handle(
        IQueryHandler<GetStaffMemberQuery, StaffMemberResponse> handler, CancellationToken cancellationToken) =>
        (await handler.Handle(new GetStaffMemberQuery(), cancellationToken)).ToOk();
}
