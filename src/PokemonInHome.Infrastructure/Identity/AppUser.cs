using Microsoft.AspNetCore.Identity;
using PokemonInHome.Domain.Staff;

namespace PokemonInHome.Infrastructure.Identity;

/// <summary>An account: email, password hash and lockout. The game data of a player is in Player, with the same id.</summary>
internal sealed class AppUser : IdentityUser<Guid>
{
    /// <summary>Null: a player.</summary>
    public StaffRole? Role { get; init; }

    public DateTimeOffset? SuspendedUntil { get; set; }

    public string? SuspensionReason { get; set; }
}
