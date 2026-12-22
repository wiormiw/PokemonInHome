using PokemonInHome.Application.Passport.GetPassport;
using PokemonInHome.Application.Passport.Travel;
using PokemonInHome.Application.Pipeline;
using PokemonInHome.Domain.Results;

namespace PokemonInHome.Application.Passport;

internal static class PassportFeature
{
    public static void AddServices(IServiceCollection services)
    {
        services.AddScoped<PassportOffice>();
        services.AddCommand<TravelCommand, Success, TravelHandler>();
        services.AddQuery<GetPassportQuery, PassportResponse, GetPassportHandler>();
    }
}
