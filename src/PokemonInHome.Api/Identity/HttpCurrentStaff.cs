using System.Security.Claims;
using PokemonInHome.Application.Abstractions.Identity;
using PokemonInHome.Application.Staff;
using PokemonInHome.Domain.Staff;

namespace PokemonInHome.Api.Identity;

internal sealed class HttpCurrentStaff(IHttpContextAccessor accessor) : ICurrentStaff
{
    public Guid Id => Guid.Parse(Claim(HttpCurrentUser.SubjectClaim));

    public StaffRole Role => Enum.Parse<StaffRole>(Claim(IStaffAccounts.RoleClaim));

    private string Claim(string type) => accessor.HttpContext?.User.FindFirstValue(type)
        ?? throw new InvalidOperationException($"The request has no staff member with a '{type}' claim.");
}
