using Microsoft.EntityFrameworkCore;
using PokemonInHome.Application.Abstractions.Identity;
using PokemonInHome.Application.Abstractions.Messaging;
using PokemonInHome.Domain.Players;
using PokemonInHome.Domain.Results;

namespace PokemonInHome.Application.Passport.GetPassport;

internal sealed class GetPassportHandler(DbContext db, ICurrentUser user, PassportOffice office) : IQueryHandler<GetPassportQuery, PassportResponse>
{
    public async Task<Result<PassportResponse>> Handle(GetPassportQuery query, CancellationToken cancellationToken)
    {
        var player = await db.Set<Player>().AsNoTracking().SingleAsync(one => one.Id == user.Id, cancellationToken);
        return new PassportResponse(
            player.TrainerId.Value, player.Name.Value, player.Hometown, player.Region, player.OpenRegions,
            await office.CanOpenRegionAsync(player, cancellationToken), player.Look);
    }
}
