using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using PokemonInHome.Application.Common;
using PokemonInHome.Application.Staff;
using PokemonInHome.Domain.Results;
using PokemonInHome.Domain.Staff;
using PokemonInHome.Infrastructure.Persistence;

namespace PokemonInHome.Infrastructure.Identity;

internal sealed class StaffAccounts(UserManager<AppUser> users, IUserStore<AppUser> store, AppDbContext db) : IStaffAccounts
{
    public Task<StaffResponse[]> ListAsync(CancellationToken cancellationToken) =>
        db.Users.Where(user => user.Role != null).OrderBy(user => user.Email).Select(user => new StaffResponse(user.Id, user.Email!, user.Role!.Value)).ToArrayAsync(cancellationToken);

    public async Task<Result<IdResponse>> AddAsync(string email, string password, StaffRole role, CancellationToken cancellationToken)
    {
        var user = new AppUser { Id = Guid.CreateVersion7(), Email = email, UserName = email, Role = role };
        var result = await store.TrackedAsync(() => users.CreateAsync(user, password));
        return result.Succeeded ? new IdResponse(user.Id) : result.ToError();
    }

    public async Task<bool> RemoveAsync(Guid id, CancellationToken cancellationToken)
    {
        if (await users.FindByIdAsync($"{id}") is not { Role: not null } user) return false;
        await store.TrackedAsync(() => users.DeleteAsync(user));
        return true;
    }
}
