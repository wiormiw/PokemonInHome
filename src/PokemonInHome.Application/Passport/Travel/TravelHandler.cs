using Microsoft.EntityFrameworkCore;
using PokemonInHome.Application.Abstractions.Identity;
using PokemonInHome.Application.Abstractions.Messaging;
using PokemonInHome.Domain.Players;
using PokemonInHome.Domain.Results;

namespace PokemonInHome.Application.Passport.Travel;

/// <summary>Two trips at the same moment cannot use one passport twice: the row version of the player refuses the later one.</summary>
internal sealed class TravelHandler(DbContext db, ICurrentUser user, PassportOffice office) : ICommandHandler<TravelCommand, Success>
{
    public async Task<Result<Success>> Handle(TravelCommand command, CancellationToken cancellationToken)
    {
        var player = await db.Set<Player>().SingleAsync(one => one.Id == user.Id, cancellationToken);
        return player.TravelTo(command.Region, await office.CanOpenRegionAsync(player, cancellationToken));
    }
}
