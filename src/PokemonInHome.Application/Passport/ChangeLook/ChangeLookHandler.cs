using Microsoft.EntityFrameworkCore;
using PokemonInHome.Application.Abstractions.Identity;
using PokemonInHome.Application.Abstractions.Messaging;
using PokemonInHome.Domain.Players;
using PokemonInHome.Domain.Results;

namespace PokemonInHome.Application.Passport.ChangeLook;

internal sealed class ChangeLookHandler(DbContext db, ICurrentUser user) : ICommandHandler<ChangeLookCommand, Success>
{
    public async Task<Result<Success>> Handle(ChangeLookCommand command, CancellationToken cancellationToken)
    {
        (await db.Set<Player>().SingleAsync(one => one.Id == user.Id, cancellationToken)).Wear(command.Look);
        return Success.Value;
    }
}
