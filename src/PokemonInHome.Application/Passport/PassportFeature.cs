using PokemonInHome.Application.Passport.ChangeLook;
using PokemonInHome.Application.Passport.GetPassport;
using PokemonInHome.Application.Passport.GetTrainerRecord;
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
        services.AddValidator<ChangeLookCommand, ChangeLookCommandValidator>();
        services.AddCommand<ChangeLookCommand, Success, ChangeLookHandler>();
        services.AddQuery<GetPassportQuery, PassportResponse, GetPassportHandler>();
        services.AddQuery<GetTrainerRecordQuery, TrainerRecordResponse, GetTrainerRecordHandler>();
    }
}
