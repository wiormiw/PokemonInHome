using PokemonInHome.Application.Events;
using PokemonInHome.Application.Pipeline;
using PokemonInHome.Application.Pokedex.GetPokedex;
using PokemonInHome.Application.Pokedex.OnPokedexChanged;
using PokemonInHome.Domain.Encounters;

namespace PokemonInHome.Application.Pokedex;

internal static class PokedexFeature
{
    public static void AddServices(IServiceCollection services)
    {
        services.AddScoped<PokedexCache>();
        services.AddQuery<GetPokedexQuery, PokedexResponse, GetPokedexHandler>();

        services.AddOutboxHandler<EncounterStarted, InvalidatePokedexHandler>();
        services.AddOutboxHandler<PokemonCaught, InvalidatePokedexHandler>();
    }
}
