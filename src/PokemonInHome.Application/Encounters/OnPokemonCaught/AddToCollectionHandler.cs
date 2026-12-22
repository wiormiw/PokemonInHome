using Microsoft.EntityFrameworkCore;
using PokemonInHome.Application.Events;
using PokemonInHome.Domain.Encounters;
using PokemonInHome.Domain.Pokemon;

namespace PokemonInHome.Application.Encounters.OnPokemonCaught;

internal sealed class AddToCollectionHandler(DbContext db, TimeProvider clock) : IInTransactionHandler<PokemonCaught>
{
    public async Task Handle(PokemonCaught domainEvent, CancellationToken cancellationToken)
    {
        // FindAsync gives the tracked encounter, with the catch that is not saved yet.
        var encounter = await db.FindAsync<Encounter>([new EncounterId(domainEvent.EncounterId)], cancellationToken);
        db.Add(OwnedPokemon.FromEncounter(encounter!, clock.GetUtcNow()));
    }
}
