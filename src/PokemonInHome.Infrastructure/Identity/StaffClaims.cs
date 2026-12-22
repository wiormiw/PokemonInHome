using System.Security.Claims;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using PokemonInHome.Application.Staff;

namespace PokemonInHome.Infrastructure.Identity;

/// <summary>Writes the role into the sign-in of a staff member. Each renewal reads it again.</summary>
internal sealed class StaffClaims(UserManager<AppUser> users, IOptions<IdentityOptions> options) : UserClaimsPrincipalFactory<AppUser>(users, options)
{
    protected override async Task<ClaimsIdentity> GenerateClaimsAsync(AppUser user)
    {
        var identity = await base.GenerateClaimsAsync(user);
        if (user.Role is { } role) identity.AddClaim(new Claim(IStaffAccounts.RoleClaim, $"{role}"));
        return identity;
    }
}
