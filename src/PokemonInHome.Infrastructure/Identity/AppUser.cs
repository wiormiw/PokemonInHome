using Microsoft.AspNetCore.Identity;

namespace PokemonInHome.Infrastructure.Identity;

/// <summary>The account of a player: email, password hash and lockout. The game data is in Player, with the same id.</summary>
internal sealed class AppUser : IdentityUser<Guid>;
