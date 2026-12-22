using PokemonInHome.Application.Encounters.GetActiveEncounter;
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
        services.AddCommand<StartEncounterCommand, EncounterResponse, StartEncounterHandler>();
        services.AddCommand<ThrowBallCommand, ThrowResponse, ThrowBallHandler>();
        services.AddQuery<GetActiveEncounterQuery, EncounterResponse, GetActiveEncounterHandler>();

        services.AddOutboxEvent<EncounterStarted>();
        services.AddInTransactionHandler<EncounterStarted, AbandonPreviousEncounterHandler>();
        services.AddInTransactionHandler<EncounterStarted, MarkSpeciesSeenHandler>();

        services.AddOutboxEvent<PokemonCaught>();
        services.AddInTransactionHandler<PokemonCaught, AddToCollectionHandler>();
        services.AddInTransactionHandler<PokemonCaught, MarkSpeciesCaughtHandler>();
    }
}
