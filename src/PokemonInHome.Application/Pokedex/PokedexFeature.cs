using PokemonInHome.Application.Events;
using PokemonInHome.Application.Pipeline;
using PokemonInHome.Application.Pokedex.GetPokedex;
using PokemonInHome.Application.Pokedex.OnPokedexChanged;
using PokemonInHome.Domain.Encounters;
using PokemonInHome.Domain.Pokemon;
using PokemonInHome.Domain.Trades;

namespace PokemonInHome.Application.Pokedex;

internal static class PokedexFeature
{
    public static void AddServices(IServiceCollection services)
    {
        services.AddScoped<PokedexCache>();
        services.AddQuery<GetPokedexQuery, PokedexResponse, GetPokedexHandler>();

        // First clear the cache, then tell the player: the client reads again at once. Handlers run in this order.
        services.AddOutboxHandler<EncounterStarted, InvalidatePokedexHandler>();
        services.AddOutboxHandler<EncounterStarted, NotifyPokedexChangedHandler>();
        services.AddOutboxHandler<PokemonCaught, InvalidatePokedexHandler>();
        services.AddOutboxHandler<PokemonCaught, NotifyPokedexChangedHandler>();
        services.AddOutboxHandler<TradeAccepted, InvalidatePokedexHandler>();
        services.AddOutboxHandler<TradeAccepted, NotifyPokedexChangedHandler>();
        services.AddOutboxHandler<PokemonGifted, InvalidatePokedexHandler>();
        services.AddOutboxHandler<PokemonGifted, NotifyPokedexChangedHandler>();
    }
}
