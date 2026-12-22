using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Identity;
using PokemonInHome.Application.Accounts;
using PokemonInHome.Infrastructure.Persistence;

namespace PokemonInHome.Infrastructure.Identity;

internal static class IdentityRegistration
{
    public static IHostApplicationBuilder AddAccounts(this IHostApplicationBuilder builder)
    {
        builder.Services
            .AddIdentityCore<AppUser>(options =>
            {
                options.User.RequireUniqueEmail = true;
                // The user name is the email, which can have any character that is valid in an email.
                options.User.AllowedUserNameCharacters = "";
                // Length protects better than rules about symbols.
                options.Password.RequiredLength = 10;
                options.Password.RequireDigit = false;
                options.Password.RequireLowercase = false;
                options.Password.RequireUppercase = false;
                options.Password.RequireNonAlphanumeric = false;
                options.Lockout.MaxFailedAccessAttempts = 5;
                options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
                options.ClaimsIdentity.UserIdClaimType = "sub";
            })
            .AddEntityFrameworkStores<AppDbContext>()
            .AddSignInManager();
        builder.Services.AddScoped<IAccounts, Accounts>();

        // The keys that protect cookies and tokens. In Postgres, so sign-ins survive a restart and work on each instance.
        builder.Services.AddDataProtection().SetApplicationName("PokemonInHome").PersistKeysToDbContext<AppDbContext>();
        return builder;
    }
}
