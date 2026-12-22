using System.Security.Claims;
using PokemonInHome.Application.Accounts.AskEmailConfirmation;
using PokemonInHome.Application.Accounts.AskPasswordReset;
using PokemonInHome.Application.Accounts.ChangePassword;
using PokemonInHome.Application.Accounts.ConfirmEmail;
using PokemonInHome.Application.Accounts.DeleteAccount;
using PokemonInHome.Application.Accounts.GetAccount;
using PokemonInHome.Application.Accounts.GetMe;
using PokemonInHome.Application.Accounts.RegisterPlayer;
using PokemonInHome.Application.Accounts.ResetPassword;
using PokemonInHome.Application.Common;
using PokemonInHome.Application.Pipeline;
using PokemonInHome.Domain.Results;

namespace PokemonInHome.Application.Accounts;

/// <summary>Accounts and players. A new use case needs one line here.</summary>
internal static class AccountsFeature
{
    public static void AddServices(IServiceCollection services)
    {
        services.AddValidator<RegisterPlayerCommand, RegisterPlayerCommandValidator>();
        services.AddCommand<RegisterPlayerCommand, IdResponse, RegisterPlayerHandler>();
        services.AddQuery<GetMeQuery, PlayerResponse, GetMeHandler>();
        services.AddQuery<GetAccountQuery, AccountResponse, GetAccountHandler>();
        services.AddValidator<ChangePasswordCommand, ChangePasswordCommandValidator>();
        services.AddCommand<ChangePasswordCommand, ClaimsPrincipal, ChangePasswordHandler>();
        services.AddCommand<AskPasswordResetCommand, Success, AskPasswordResetHandler>();
        services.AddValidator<ResetPasswordCommand, ResetPasswordCommandValidator>();
        services.AddCommand<ResetPasswordCommand, Success, ResetPasswordHandler>();
        services.AddCommand<AskEmailConfirmationCommand, Success, AskEmailConfirmationHandler>();
        services.AddCommand<ConfirmEmailCommand, Success, ConfirmEmailHandler>();
        services.AddScoped<PlayerEraser>();
        services.AddValidator<DeleteAccountCommand, DeleteAccountCommandValidator>();
        services.AddCommand<DeleteAccountCommand, Success, DeleteAccountHandler>();
    }
}
