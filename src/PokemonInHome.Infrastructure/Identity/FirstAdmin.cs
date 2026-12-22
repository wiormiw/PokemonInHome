using Microsoft.EntityFrameworkCore;
using PokemonInHome.Application.Staff;
using PokemonInHome.Domain.Results;
using PokemonInHome.Domain.Staff;
using PokemonInHome.Infrastructure.Persistence;

namespace PokemonInHome.Infrastructure.Identity;

internal static class FirstAdmin
{
    /// <summary>
    /// Makes an admin from <c>Staff:AdminEmail</c> and <c>Staff:AdminPassword</c> when there is none. That one adds the others.
    /// After a change of the password in the admin client, the setting does nothing.
    /// </summary>
    public static async Task MakeFirstAdminAsync(this IServiceProvider services)
    {
        var settings = services.GetRequiredService<IConfiguration>().GetSection("Staff");
        if (settings["AdminEmail"] is not { Length: > 0 } email) return;
        await using var scope = services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        if (await db.Users.AnyAsync(user => user.Role == StaffRole.Admin)) return;
        var added = await scope.ServiceProvider.GetRequiredService<IStaffAccounts>().AddAsync(email, settings["AdminPassword"] ?? "", StaffRole.Admin, CancellationToken.None);
        if (added is ValidationError invalid) throw new InvalidOperationException($"Staff:AdminEmail or Staff:AdminPassword: {string.Join(" ", invalid.Errors.SelectMany(one => one.Value))}");
        if (added is Error error) throw new InvalidOperationException($"Staff:AdminEmail: {error.Message}");
        await db.SaveChangesAsync();
    }
}
