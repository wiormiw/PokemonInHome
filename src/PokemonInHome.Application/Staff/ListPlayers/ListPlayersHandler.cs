using Microsoft.EntityFrameworkCore;
using PokemonInHome.Application.Abstractions.Identity;
using PokemonInHome.Application.Abstractions.Messaging;
using PokemonInHome.Application.Accounts;
using PokemonInHome.Application.Friends;
using PokemonInHome.Domain.Players;
using PokemonInHome.Domain.Results;
using PokemonInHome.Domain.Staff;

namespace PokemonInHome.Application.Staff.ListPlayers;

/// <summary>Finds players by the start of their name, by trainer ID or by email. Without a search it gives the newest ones.</summary>
internal sealed class ListPlayersHandler(DbContext db, IAccounts accounts, ICurrentStaff staff, TimeProvider clock) : IQueryHandler<ListPlayersQuery, PlayerRowResponse[]>
{
    private const int Max = 50;

    public async Task<Result<PlayerRowResponse[]>> Handle(ListPlayersQuery query, CancellationToken cancellationToken)
    {
        var search = query.Search?.Trim() ?? "";
        // Postgres refuses a zero character.
        if (search.Contains('\0')) return Array.Empty<PlayerRowResponse>();
        var seesEmails = staff.Role.May(Permission.DeletePlayers);
        var players = db.Set<Player>().AsNoTracking().Where(player => player.LeftAt == null);
        if (search.Contains('@'))
        {
            if (!seesEmails || await accounts.FindByEmailAsync(search, cancellationToken) is not { } id) return Array.Empty<PlayerRowResponse>();
            players = players.Where(player => player.Id == id);
        }
        else if (search.Length > 0)
        {
            var (start, number) = (search.ToUpperInvariant(), TrainerId.Read(search));
            players = players.Where(player => player.NormalizedName.StartsWith(start) || player.TrainerId == number);
        }
        var page = await players.OrderByDescending(player => player.CreatedAt).Take(Max).ToListAsync(cancellationToken);
        var ids = page.Select(player => player.Id).ToArray();
        var now = clock.GetUtcNow();
        var online = await db.LiveConnections(now).Where(connection => ids.Contains(connection.PlayerId)).Select(connection => connection.PlayerId).ToListAsync(cancellationToken);
        var known = await accounts.ListAsync(ids, cancellationToken);
        return page.Select(player =>
        {
            var account = known.GetValueOrDefault(player.Id);
            var suspension = account?.Suspension is { } one && one.Until > now ? one : null;
            return new PlayerRowResponse(player.Id.Value, player.Name.Value, player.TrainerId.Value, player.Region, player.CreatedAt, online.Contains(player.Id),
                seesEmails ? account?.Email : null, suspension?.Until, suspension?.Reason, player.Look);
        }).ToArray();
    }
}
