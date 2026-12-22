using Microsoft.EntityFrameworkCore;
using PokemonInHome.Application.Abstractions.Identity;
using PokemonInHome.Application.Abstractions.Messaging;
using PokemonInHome.Domain.Pokemon;
using PokemonInHome.Domain.Results;

namespace PokemonInHome.Application.Pokemon.RenamePokemon;

internal sealed class RenamePokemonHandler(DbContext db, ICurrentUser user) : ICommandHandler<RenamePokemonCommand, Success>
{
    public async Task<Result<Success>> Handle(RenamePokemonCommand command, CancellationToken cancellationToken)
    {
        var id = new OwnedPokemonId(command.PokemonId);
        if (await db.Set<OwnedPokemon>().SingleOrDefaultAsync(one => one.Id == id && one.OwnerId == user.Id, cancellationToken) is not { } pokemon)
            return OwnedPokemonErrors.NotFound(id);

        Nickname? nickname = null;
        if (!string.IsNullOrEmpty(command.Nickname))
        {
            var created = Nickname.Create(command.Nickname);
            if (created is Error error) return error;
            nickname = (Nickname)created.Value!;
        }
        pokemon.Rename(nickname);
        return Success.Value;
    }
}
