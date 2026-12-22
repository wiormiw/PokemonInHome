using Microsoft.EntityFrameworkCore;
using PokemonInHome.Application.Abstractions.Identity;
using PokemonInHome.Application.Abstractions.Messaging;
using PokemonInHome.Domain.Players;
using PokemonInHome.Domain.Results;

namespace PokemonInHome.Application.Accounts.GetMe;

internal sealed class GetMeHandler(DbContext db, ICurrentUser user) : IQueryHandler<GetMeQuery, PlayerResponse>
{
    public async Task<Result<PlayerResponse>> Handle(GetMeQuery query, CancellationToken cancellationToken) =>
        await db.Set<Player>()
            .Where(player => player.Id == user.Id)
            .Select(player => new PlayerResponse(player.Id.Value, player.Name.Value))
            .SingleOrDefaultAsync(cancellationToken) is { } response ? response : AccountErrors.SignInFailed;
}
