using Microsoft.AspNetCore.Http.HttpResults;
using PokemonInHome.Api.Contracts;
using PokemonInHome.Api.Http;
using PokemonInHome.Application.Abstractions.Messaging;
using PokemonInHome.Application.Encounters;
using PokemonInHome.Application.Encounters.StartEncounter;

namespace PokemonInHome.Api.Endpoints.Encounters;

internal static class StartEncounterEndpoint
{
    public static void Map(IEndpointRouteBuilder encounters) => encounters
        .MapPost("/", Handle)
        .WithName("StartEncounter")
        .WithSummary("Look for a wild Pokémon in a place of the current region. It replaces the active encounter.")
        .ProducesProblem(StatusCodes.Status400BadRequest)
        .ProducesProblem(StatusCodes.Status409Conflict);

    private static async Task<Results<Created<EncounterResponse>, ProblemHttpResult>> Handle(
        EncounterRequest request, ICommandHandler<StartEncounterCommand, EncounterResponse> handler, CancellationToken cancellationToken) =>
        (await handler.Handle(new StartEncounterCommand(request.Place), cancellationToken)).ToCreated(_ => "/api/encounters/active");
}
