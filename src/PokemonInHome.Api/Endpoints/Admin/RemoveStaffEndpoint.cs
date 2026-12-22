using Microsoft.AspNetCore.Http.HttpResults;
using PokemonInHome.Api.Http;
using PokemonInHome.Application.Abstractions.Messaging;
using PokemonInHome.Application.Staff.RemoveStaff;
using PokemonInHome.Domain.Results;
using PokemonInHome.Domain.Staff;

namespace PokemonInHome.Api.Endpoints.Admin;

internal static class RemoveStaffEndpoint
{
    public static void Map(IEndpointRouteBuilder admin) => admin
        .MapDelete("/staff/{id:guid}", Handle)
        .RequireAuthorization(nameof(Permission.ManageStaff))
        .WithName("RemoveStaff")
        .WithSummary("Remove a member. Nobody can remove themself")
        .ProducesProblem(StatusCodes.Status404NotFound);

    private static async Task<Results<NoContent, ProblemHttpResult>> Handle(
        Guid id, ICommandHandler<RemoveStaffCommand, Success> handler, CancellationToken cancellationToken) =>
        (await handler.Handle(new RemoveStaffCommand(id), cancellationToken)).ToNoContent();
}
