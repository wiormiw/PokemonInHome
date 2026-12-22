using Microsoft.AspNetCore.Http.HttpResults;
using PokemonInHome.Api.Http;
using PokemonInHome.Application.Abstractions.Messaging;
using PokemonInHome.Application.Encounters;
using PokemonInHome.Application.Encounters.StartEncounter;

namespace PokemonInHome.Api.Endpoints.Encounters;

internal static class MeetLegendEndpoint
{
    public static void Map(IEndpointRouteBuilder encounters) => encounters
        .MapPost("/legend", Handle)
        .WithName("MeetLegend")
        .WithSummary("Meet the legendary Pokémon that is near. One that gets away is gone, until luck brings one again.")
        .ProducesProblem(StatusCodes.Status409Conflict);

    private static async Task<Results<Created<EncounterResponse>, ProblemHttpResult>> Handle(
        ICommandHandler<StartEncounterCommand, EncounterResponse> handler, CancellationToken cancellationToken) =>
        (await handler.Handle(new StartEncounterCommand(Place: null), cancellationToken)).ToCreated(_ => "/api/encounters/active");
}
