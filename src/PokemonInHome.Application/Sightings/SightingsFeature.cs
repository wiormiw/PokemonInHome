using PokemonInHome.Application.Common;
using PokemonInHome.Application.Events;
using PokemonInHome.Application.Pipeline;
using PokemonInHome.Application.Sightings.GetImport;
using PokemonInHome.Application.Sightings.GetStatistics;
using PokemonInHome.Application.Sightings.OnSightingsImported;
using PokemonInHome.Application.Sightings.UploadSightings;
using PokemonInHome.Domain.Sightings;

namespace PokemonInHome.Application.Sightings;

internal static class SightingsFeature
{
    public static void AddServices(IServiceCollection services)
    {
        services.AddCommand<UploadSightingsCommand, IdResponse, UploadSightingsHandler>();
        services.AddQuery<GetImportQuery, ImportResponse, GetImportHandler>();
        services.AddQuery<GetStatisticsQuery, StatisticsResponse, GetStatisticsHandler>();
        services.AddOutboxHandler<SightingsImported, NotifyImportHandler>();
    }
}
