using Microsoft.EntityFrameworkCore;
using PokemonInHome.Application.Abstractions.Messaging;
using PokemonInHome.Domain.Encounters;
using PokemonInHome.Domain.Players;
using PokemonInHome.Domain.Pokemon;
using PokemonInHome.Domain.Results;
using PokemonInHome.Domain.Species;

namespace PokemonInHome.Application.Cards.GetCard;

internal sealed class GetCardHandler(DbContext db) : IQueryHandler<GetCardQuery, CardResponse>
{
    public async Task<Result<CardResponse>> Handle(GetCardQuery query, CancellationToken cancellationToken)
    {
        var code = query.Code.ToUpperInvariant();
        return await (
            from pokemon in db.Set<OwnedPokemon>()
            where pokemon.CardCode == code
            join trainer in db.Set<Player>() on pokemon.OriginalTrainerId equals trainer.Id
            join species in db.Set<PokemonSpecies>() on pokemon.SpeciesId equals species.Id
            select new CardResponse(
                code, species.Id.Value, species.Name, pokemon.Level, pokemon.IsShiny, species.Place == null, species.CaptureRate <= EncounterRules.RareCaptureRate,
                species.Type1, species.Type2, species.Place,
                trainer.Name.Value, trainer.TrainerId.Value, pokemon.CaughtAt,
                pokemon.OwnerId == null ? CardState.Free : pokemon.OwnerId == pokemon.OriginalTrainerId ? CardState.WithTrainer : CardState.WithSomebodyElse))
            .SingleOrDefaultAsync(cancellationToken) is { } card
            ? card
            : OwnedPokemonErrors.CardNotFound;
    }
}
