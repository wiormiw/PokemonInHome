using Microsoft.AspNetCore.Http.HttpResults;
using PokemonInHome.Api.Http;
using PokemonInHome.Application.Abstractions.Messaging;
using PokemonInHome.Application.Staff.ListPlayers;
using PokemonInHome.Domain.Staff;

namespace PokemonInHome.Api.Endpoints.Admin;

internal static class ListPlayersEndpoint
{
    public static void Map(IEndpointRouteBuilder admin) => admin
        .MapGet("/players", Handle)
        .RequireAuthorization(nameof(Permission.SuspendPlayers))
        .WithName("ListPlayers")
        .WithSummary("Find players by the start of their name, by trainer ID or by email. Without a search: the newest");

    private static async Task<Results<Ok<PlayerRowResponse[]>, ProblemHttpResult>> Handle(
        string? search, IQueryHandler<ListPlayersQuery, PlayerRowResponse[]> handler, CancellationToken cancellationToken) =>
        (await handler.Handle(new ListPlayersQuery(search), cancellationToken)).ToOk();
}
