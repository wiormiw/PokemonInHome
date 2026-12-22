using Microsoft.EntityFrameworkCore;
using PokemonInHome.Application.Abstractions.Messaging;
using PokemonInHome.Application.Friends;
using PokemonInHome.Domain.Chats;
using PokemonInHome.Domain.Players;
using PokemonInHome.Domain.Results;

namespace PokemonInHome.Application.Staff.GetOverview;

internal sealed class GetOverviewHandler(DbContext db, TimeProvider clock) : IQueryHandler<GetOverviewQuery, OverviewResponse>
{
    public async Task<Result<OverviewResponse>> Handle(GetOverviewQuery query, CancellationToken cancellationToken)
    {
        var now = clock.GetUtcNow();
        var weekAgo = now.AddDays(-7);
        var players = db.Set<Player>().Where(player => player.LeftAt == null);
        return new OverviewResponse(
            await players.CountAsync(cancellationToken),
            await players.CountAsync(player => player.CreatedAt > weekAgo, cancellationToken),
            await db.LiveConnections(now).Select(connection => connection.PlayerId).Distinct().CountAsync(cancellationToken),
            await db.Set<MessageReport>().Where(report => report.ClosedAt == null).Select(report => report.MessageId).Distinct().CountAsync(cancellationToken));
    }
}
