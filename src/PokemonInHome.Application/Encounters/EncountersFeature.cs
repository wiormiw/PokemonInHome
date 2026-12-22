using PokemonInHome.Application.Encounters.GetActiveEncounter;
using PokemonInHome.Application.Encounters.GetLegend;
using PokemonInHome.Application.Encounters.OnEncounterStarted;
using PokemonInHome.Application.Encounters.OnPokemonCaught;
using PokemonInHome.Application.Encounters.StartEncounter;
using PokemonInHome.Application.Encounters.ThrowBall;
using PokemonInHome.Application.Events;
using PokemonInHome.Application.Pipeline;
using PokemonInHome.Domain.Encounters;

namespace PokemonInHome.Application.Encounters;

internal static class EncountersFeature
{
    public static void AddServices(IServiceCollection services)
    {
        services.AddScoped<LegendWatch>();
        services.AddCommand<StartEncounterCommand, EncounterResponse, StartEncounterHandler>();
        services.AddCommand<ThrowBallCommand, ThrowResponse, ThrowBallHandler>();
        services.AddQuery<GetLegendQuery, LegendResponse, GetLegendHandler>();
        services.AddQuery<GetActiveEncounterQuery, EncounterResponse, GetActiveEncounterHandler>();

        services.AddInTransactionHandler<EncounterStarted, AbandonPreviousEncounterHandler>();
        services.AddInTransactionHandler<EncounterStarted, MarkSpeciesSeenHandler>();

        services.AddInTransactionHandler<PokemonCaught, AddToCollectionHandler>();
        services.AddInTransactionHandler<PokemonCaught, MarkSpeciesCaughtHandler>();
    }
}
