using PokemonInHome.Infrastructure.Caching;
using PokemonInHome.Infrastructure.Identity;
using PokemonInHome.Infrastructure.Persistence;

namespace PokemonInHome.Infrastructure;

/// <summary>Registers the adapters of the outside world.</summary>
public static class DependencyInjection
{
    public static IHostApplicationBuilder AddInfrastructure(this IHostApplicationBuilder builder)
    {
        // One clock for the whole app. Tests replace it with a fake clock.
        builder.Services.AddSingleton(TimeProvider.System);
        builder.AddPersistence();
        builder.AddAccounts();
        builder.AddCaching();
        return builder;
    }
}
