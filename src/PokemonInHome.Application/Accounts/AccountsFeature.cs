using PokemonInHome.Application.Accounts.GetMe;
using PokemonInHome.Application.Accounts.RegisterPlayer;
using PokemonInHome.Application.Common;
using PokemonInHome.Application.Pipeline;

namespace PokemonInHome.Application.Accounts;

/// <summary>Accounts and players. A new use case needs one line here.</summary>
internal static class AccountsFeature
{
    public static void AddServices(IServiceCollection services)
    {
        services.AddValidator<RegisterPlayerCommand, RegisterPlayerCommandValidator>();
        services.AddCommand<RegisterPlayerCommand, IdResponse, RegisterPlayerHandler>();
        services.AddQuery<GetMeQuery, PlayerResponse, GetMeHandler>();
    }
}
