using PokemonInHome.Application.Encounters.GetActiveEncounter;
using PokemonInHome.Application.Encounters.OnEncounterStarted;
using PokemonInHome.Application.Encounters.StartEncounter;
using PokemonInHome.Application.Events;
using PokemonInHome.Application.Pipeline;
using PokemonInHome.Domain.Encounters;

namespace PokemonInHome.Application.Encounters;

internal static class EncountersFeature
{
    public static void AddServices(IServiceCollection services)
    {
        services.AddCommand<StartEncounterCommand, EncounterResponse, StartEncounterHandler>();
        services.AddQuery<GetActiveEncounterQuery, EncounterResponse, GetActiveEncounterHandler>();

        services.AddOutboxEvent<EncounterStarted>();
        services.AddInTransactionHandler<EncounterStarted, AbandonPreviousEncounterHandler>();
        services.AddInTransactionHandler<EncounterStarted, MarkSpeciesSeenHandler>();
    }
}
