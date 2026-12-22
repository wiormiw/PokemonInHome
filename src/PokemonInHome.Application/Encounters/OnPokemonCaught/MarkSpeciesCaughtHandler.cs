using Microsoft.EntityFrameworkCore;
using PokemonInHome.Application.Events;
using PokemonInHome.Application.Pokedex;
using PokemonInHome.Domain.Encounters;
using PokemonInHome.Domain.Players;
using PokemonInHome.Domain.Species;

namespace PokemonInHome.Application.Encounters.OnPokemonCaught;

internal sealed class MarkSpeciesCaughtHandler(DbContext db, TimeProvider clock) : IInTransactionHandler<PokemonCaught>
{
    public Task Handle(PokemonCaught domainEvent, CancellationToken cancellationToken) =>
        db.MarkCaughtAsync(new PlayerId(domainEvent.PlayerId), new SpeciesId(domainEvent.SpeciesId), clock.GetUtcNow(), cancellationToken);
}
