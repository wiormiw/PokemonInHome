using PokemonInHome.Application.Common.Telemetry;
using PokemonInHome.Application.Events;
using PokemonInHome.Application.TodoLists;

namespace PokemonInHome.Application;

/// <summary>Registers all use cases. Each feature has one line here. There is no assembly scan.</summary>
public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddDomainEvents();
        // The host adds the meter factory.
        services.AddSingleton<AppMetrics>();

        TodoListsFeature.AddServices(services);
        return services;
    }
}
