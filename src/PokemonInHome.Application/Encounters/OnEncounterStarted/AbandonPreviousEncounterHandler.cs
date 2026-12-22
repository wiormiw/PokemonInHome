using Microsoft.EntityFrameworkCore;
using PokemonInHome.Application.Events;
using PokemonInHome.Domain.Abstractions;
using PokemonInHome.Domain.Encounters;
using PokemonInHome.Domain.Players;

namespace PokemonInHome.Application.Encounters.OnEncounterStarted;

/// <summary>A player has one active encounter. A unique index also enforces it, for two starts at the same time.</summary>
internal sealed class AbandonPreviousEncounterHandler(DbContext db, TimeProvider clock) : IInTransactionHandler<EncounterStarted>
{
    public async Task Handle(EncounterStarted domainEvent, CancellationToken cancellationToken)
    {
        var player = new PlayerId(domainEvent.PlayerId);
        // The new encounter is not in the database yet, so this finds only the previous one.
        var previous = await db.Set<Encounter>()
            .SingleOrDefaultAsync(encounter => encounter.PlayerId == player && encounter.State == EncounterState.Active, cancellationToken);
        // Two starts at the same moment both pass the first check of the cooldown. The later one stops here.
        if (previous?.StartedAt > clock.GetUtcNow() - EncounterRules.Cooldown)
            throw new DomainException(EncounterErrors.TooSoon.Code, EncounterErrors.TooSoon.Message);
        previous?.Abandon();
    }
}
