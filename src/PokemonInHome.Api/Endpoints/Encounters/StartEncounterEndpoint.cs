using Microsoft.AspNetCore.Http.HttpResults;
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
        .WithSummary("Look for a wild Pokémon. It replaces the active encounter.")
        .ProducesProblem(StatusCodes.Status409Conflict);

    private static async Task<Results<Created<EncounterResponse>, ProblemHttpResult>> Handle(
        ICommandHandler<StartEncounterCommand, EncounterResponse> handler, CancellationToken cancellationToken) =>
        (await handler.Handle(new StartEncounterCommand(), cancellationToken)).ToCreated(_ => "/api/encounters/active");
}
