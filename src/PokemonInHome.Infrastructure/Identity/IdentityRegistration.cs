using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Identity;
using PokemonInHome.Application.Accounts;
using PokemonInHome.Infrastructure.Mail;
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
            .AddSignInManager()
            // The tokens in the emails.
            .AddTokenProvider<DataProtectorTokenProvider<AppUser>>(TokenOptions.DefaultProvider);
        builder.Services.Configure<DataProtectionTokenProviderOptions>(options => options.TokenLifespan = TimeSpan.FromHours(2));
        // How long a cookie from before a new password still works. It costs one small query for each player and minute.
        builder.Services.Configure<SecurityStampValidatorOptions>(options => options.ValidationInterval = TimeSpan.FromMinutes(1));
        builder.Services.AddOptions<MailOptions>().BindConfiguration(MailOptions.Section).ValidateDataAnnotations()
            .Validate(mail => mail.IsComplete, "With Mail:Host, also Mail:From and Mail:GameUrl are needed.").ValidateOnStart();
        builder.Services.AddHostedService<MailJob>();
        builder.Services.AddScoped<IAccounts, Accounts>();

        // The keys that protect cookies and tokens. In Postgres, so sign-ins survive a restart and work on each instance.
        builder.Services.AddDataProtection().SetApplicationName("PokemonInHome").PersistKeysToDbContext<AppDbContext>();
        return builder;
    }
}
