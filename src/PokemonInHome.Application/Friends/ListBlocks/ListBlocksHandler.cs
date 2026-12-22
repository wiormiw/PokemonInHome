using Microsoft.EntityFrameworkCore;
using PokemonInHome.Application.Abstractions.Identity;
using PokemonInHome.Application.Abstractions.Messaging;
using PokemonInHome.Domain.Players;
using PokemonInHome.Domain.Results;

namespace PokemonInHome.Application.Friends.ListBlocks;

internal sealed class ListBlocksHandler(DbContext db, ICurrentUser user) : IQueryHandler<ListBlocksQuery, string[]>
{
    public async Task<Result<string[]>> Handle(ListBlocksQuery query, CancellationToken cancellationToken) =>
        await db.BlocksOf(user.Id).Join(db.Set<Player>(), block => block.BlockedId, player => player.Id, (block, player) => player)
            .OrderBy(player => player.NormalizedName).Select(player => player.Name.Value).ToArrayAsync(cancellationToken);
}
