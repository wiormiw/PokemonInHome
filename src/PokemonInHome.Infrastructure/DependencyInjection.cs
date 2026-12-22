using PokemonInHome.Application.Realtime;
using PokemonInHome.Application.Sightings;
using PokemonInHome.Infrastructure.Battles;
using PokemonInHome.Infrastructure.Caching;
using PokemonInHome.Infrastructure.Identity;
using PokemonInHome.Infrastructure.Persistence;
using PokemonInHome.Infrastructure.Realtime;
using PokemonInHome.Infrastructure.Sightings;
using PokemonInHome.Infrastructure.Storage;

namespace PokemonInHome.Infrastructure;

/// <summary>Registers the adapters of the outside world.</summary>
public static class DependencyInjection
{
    public static IHostApplicationBuilder AddInfrastructure(this IHostApplicationBuilder builder)
    {
        // One clock for the whole app. Tests replace it with a fake clock.
        builder.Services.AddSingleton(TimeProvider.System);
        // The dice of the game. Tests replace it to fix a roll.
        builder.Services.AddSingleton(Random.Shared);
        builder.AddPersistence();
        builder.AddAccounts();
        builder.AddCaching();
        builder.AddStorage();

        // The sightings import: uploads wait in object storage, and a background service reads them.
        builder.Services.AddOptions<SightingOptions>().BindConfiguration(SightingOptions.Section).ValidateDataAnnotations().ValidateOnStart();
        builder.Services.AddSingleton<SightingFiles>();
        builder.Services.AddSingleton<ISightingFiles>(provider => provider.GetRequiredService<SightingFiles>());
        builder.Services.AddHostedService<SightingImporter>();
        builder.Services.AddHostedService<BattleReferee>();
        builder.Services.AddSingleton<Presence>();
        builder.Services.AddSingleton<IPresence>(provider => provider.GetRequiredService<Presence>());
        builder.Services.AddHostedService(provider => provider.GetRequiredService<Presence>());
        return builder;
    }
}
