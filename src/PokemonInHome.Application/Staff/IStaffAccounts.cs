using PokemonInHome.Application.Common;
using PokemonInHome.Domain.Results;
using PokemonInHome.Domain.Staff;

namespace PokemonInHome.Application.Staff;

/// <summary>The accounts of the people who run the game. They sign in the same way as players, and have no player.</summary>
public interface IStaffAccounts
{
    /// <summary>The claim with the <see cref="StaffRole"/>. A player has none.</summary>
    const string RoleClaim = "role";

    Task<StaffResponse[]> ListAsync(CancellationToken cancellationToken);

    /// <summary>Adds the account to the current save.</summary>
    Task<Result<IdResponse>> AddAsync(string email, string password, StaffRole role, CancellationToken cancellationToken);

    /// <summary>False: this account is not in the staff.</summary>
    Task<bool> RemoveAsync(Guid id, CancellationToken cancellationToken);
}
