using Microsoft.EntityFrameworkCore;
using PokemonInHome.Application.Events;
using PokemonInHome.Application.Pokedex;
using PokemonInHome.Domain.Encounters;

namespace PokemonInHome.Application.Encounters.OnPokemonCaught;

internal sealed class MarkSpeciesCaughtHandler(DbContext db, TimeProvider clock) : IInTransactionHandler<PokemonCaught>
{
    public async Task Handle(PokemonCaught domainEvent, CancellationToken cancellationToken)
    {
        var encounter = await db.FindAsync<Encounter>([new EncounterId(domainEvent.EncounterId)], cancellationToken);
        await db.MarkCaughtAsync(encounter!.PlayerId, encounter.SpeciesId, encounter.IsShiny, clock.GetUtcNow(), cancellationToken);
    }
}
