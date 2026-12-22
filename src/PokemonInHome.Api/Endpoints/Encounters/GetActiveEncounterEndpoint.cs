using Microsoft.AspNetCore.Http.HttpResults;
using PokemonInHome.Api.Http;
using PokemonInHome.Application.Abstractions.Messaging;
using PokemonInHome.Application.Encounters;
using PokemonInHome.Application.Encounters.GetActiveEncounter;

namespace PokemonInHome.Api.Endpoints.Encounters;

internal static class GetActiveEncounterEndpoint
{
    public static void Map(IEndpointRouteBuilder encounters) => encounters
        .MapGet("/active", Handle)
        .WithName("GetActiveEncounter")
        .WithSummary("The Pokémon in front of the player, for example after a page reload")
        .ProducesProblem(StatusCodes.Status404NotFound);

    private static async Task<Results<Ok<EncounterResponse>, ProblemHttpResult>> Handle(
        IQueryHandler<GetActiveEncounterQuery, EncounterResponse> handler, CancellationToken cancellationToken) =>
        (await handler.Handle(new GetActiveEncounterQuery(), cancellationToken)).ToOk();
}
