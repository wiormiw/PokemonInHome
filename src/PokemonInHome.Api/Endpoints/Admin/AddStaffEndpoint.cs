using Microsoft.AspNetCore.Http.HttpResults;
using PokemonInHome.Api.Contracts;
using PokemonInHome.Api.Http;
using PokemonInHome.Application.Abstractions.Messaging;
using PokemonInHome.Application.Common;
using PokemonInHome.Application.Staff.AddStaff;
using PokemonInHome.Domain.Staff;

namespace PokemonInHome.Api.Endpoints.Admin;

internal static class AddStaffEndpoint
{
    public static void Map(IEndpointRouteBuilder admin) => admin
        .MapPost("/staff", Handle)
        .RequireAuthorization(nameof(Permission.ManageStaff))
        .WithName("AddStaff")
        .WithSummary("Add a member with a first password")
        .ProducesValidationProblem();

    private static async Task<Results<Created<IdResponse>, ProblemHttpResult>> Handle(
        AddStaffRequest request, ICommandHandler<AddStaffCommand, IdResponse> handler, CancellationToken cancellationToken) =>
        (await handler.Handle(new AddStaffCommand(request.Email, request.Password, request.Role), cancellationToken)).ToCreated(added => $"/api/admin/staff/{added.Id}");
}
