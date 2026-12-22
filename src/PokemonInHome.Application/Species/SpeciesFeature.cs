using PokemonInHome.Application.Pipeline;
using PokemonInHome.Application.Species.ListSpecies;

namespace PokemonInHome.Application.Species;

internal static class SpeciesFeature
{
    public static void AddServices(IServiceCollection services)
    {
        services.AddScoped<SpeciesCatalog>();
        services.AddQuery<ListSpeciesQuery, SpeciesResponse[], ListSpeciesHandler>();
    }
}
