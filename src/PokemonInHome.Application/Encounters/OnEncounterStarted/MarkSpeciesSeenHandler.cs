using Microsoft.EntityFrameworkCore;
using PokemonInHome.Application.Events;
using PokemonInHome.Domain.Encounters;
using PokemonInHome.Domain.Players;
using PokemonInHome.Domain.Pokedex;
using PokemonInHome.Domain.Species;

namespace PokemonInHome.Application.Encounters.OnEncounterStarted;

internal sealed class MarkSpeciesSeenHandler(DbContext db, TimeProvider clock) : IInTransactionHandler<EncounterStarted>
{
    public async Task Handle(EncounterStarted domainEvent, CancellationToken cancellationToken)
    {
        var (player, species) = (new PlayerId(domainEvent.PlayerId), new SpeciesId(domainEvent.SpeciesId));
        if (!await db.Set<PokedexEntry>().AnyAsync(entry => entry.PlayerId == player && entry.SpeciesId == species, cancellationToken))
            db.Add(PokedexEntry.See(player, species, clock.GetUtcNow()));
    }
}
