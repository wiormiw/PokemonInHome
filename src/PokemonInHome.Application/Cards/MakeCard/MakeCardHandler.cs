using Microsoft.EntityFrameworkCore;
using PokemonInHome.Application.Abstractions.Identity;
using PokemonInHome.Application.Abstractions.Messaging;
using PokemonInHome.Domain.Pokemon;
using PokemonInHome.Domain.Results;

namespace PokemonInHome.Application.Cards.MakeCard;

internal sealed class MakeCardHandler(DbContext db, ICurrentUser user) : ICommandHandler<MakeCardCommand, CardCodeResponse>
{
    public async Task<Result<CardCodeResponse>> Handle(MakeCardCommand command, CancellationToken cancellationToken)
    {
        var id = new OwnedPokemonId(command.PokemonId);
        return await db.Set<OwnedPokemon>().SingleOrDefaultAsync(one => one.Id == id && one.OwnerId == user.Id, cancellationToken) is { } pokemon
            ? new CardCodeResponse(pokemon.ShowToTheWorld())
            : OwnedPokemonErrors.NotFound(id);
    }
}
