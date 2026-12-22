using Microsoft.EntityFrameworkCore;
using PokemonInHome.Application.Abstractions.Identity;
using PokemonInHome.Application.Abstractions.Messaging;
using PokemonInHome.Domain.Players;
using PokemonInHome.Domain.Pokemon;
using PokemonInHome.Domain.Results;
using PokemonInHome.Domain.Species;
using PokemonInHome.Domain.Trades;

namespace PokemonInHome.Application.Passport.GetTrainerRecord;

/// <summary>shortcut: it counts the rows of the trainer each time, keep the numbers on the player when somebody has many thousands</summary>
internal sealed class GetTrainerRecordHandler(DbContext db, ICurrentUser user) : IQueryHandler<GetTrainerRecordQuery, TrainerRecordResponse>
{
    public async Task<Result<TrainerRecordResponse>> Handle(GetTrainerRecordQuery query, CancellationToken cancellationToken)
    {
        // A released Pokémon keeps its row, so each catch is still there.
        var caught = db.Set<OwnedPokemon>().Where(one => one.OriginalTrainerId == user.Id);
        return await db.Set<Player>().Where(player => player.Id == user.Id)
            .Select(player => new TrainerRecordResponse(
                player.CreatedAt,
                caught.Count(),
                caught.Count(one => one.IsShiny),
                caught.Count(one => db.Set<PokemonSpecies>().Any(species => species.Id == one.SpeciesId && species.Place == null)),
                db.Set<TradeOffer>().Count(trade => trade.State == TradeState.Accepted && (trade.ProposerId == user.Id || trade.RecipientId == user.Id))))
            .SingleAsync(cancellationToken);
    }
}
