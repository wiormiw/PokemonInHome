using PokemonInHome.Application.Accounts;
using PokemonInHome.Application.Battles;
using PokemonInHome.Application.Cards;
using PokemonInHome.Application.Chats;
using PokemonInHome.Application.Common.Telemetry;
using PokemonInHome.Application.Encounters;
using PokemonInHome.Application.Events;
using PokemonInHome.Application.Feed;
using PokemonInHome.Application.Friends;
using PokemonInHome.Application.Passport;
using PokemonInHome.Application.Pokedex;
using PokemonInHome.Application.Pokemon;
using PokemonInHome.Application.Sightings;
using PokemonInHome.Application.Species;
using PokemonInHome.Application.Sprites;
using PokemonInHome.Application.Staff;
using PokemonInHome.Application.Trades;

namespace PokemonInHome.Application;

/// <summary>Registers all use cases. Each feature has one line here. There is no assembly scan.</summary>
public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddDomainEvents();
        // The host adds the meter factory.
        services.AddSingleton<AppMetrics>();

        AccountsFeature.AddServices(services);
        SpeciesFeature.AddServices(services);
        SpritesFeature.AddServices(services);
        EncountersFeature.AddServices(services);
        PokemonFeature.AddServices(services);
        CardsFeature.AddServices(services);
        PokedexFeature.AddServices(services);
        PassportFeature.AddServices(services);
        FriendsFeature.AddServices(services);
        ChatsFeature.AddServices(services);
        FeedFeature.AddServices(services);
        TradesFeature.AddServices(services);
        SightingsFeature.AddServices(services);
        BattlesFeature.AddServices(services);
        StaffFeature.AddServices(services);
        return services;
    }
}
