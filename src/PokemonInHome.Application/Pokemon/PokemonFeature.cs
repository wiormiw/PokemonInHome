using PokemonInHome.Application.Common.Paging;
using PokemonInHome.Application.Events;
using PokemonInHome.Application.Pipeline;
using PokemonInHome.Application.Pokemon.GiftPokemon;
using PokemonInHome.Application.Pokemon.LearnMoves;
using PokemonInHome.Application.Pokemon.ListGifts;
using PokemonInHome.Application.Pokemon.ListMyPokemon;
using PokemonInHome.Application.Pokemon.ListPlayerPokemon;
using PokemonInHome.Application.Pokemon.OnPokemonGifted;
using PokemonInHome.Application.Pokemon.ReleasePokemon;
using PokemonInHome.Application.Pokemon.RenamePokemon;
using PokemonInHome.Domain.Pokemon;
using PokemonInHome.Domain.Results;

namespace PokemonInHome.Application.Pokemon;

internal static class PokemonFeature
{
    public static void AddServices(IServiceCollection services)
    {
        services.AddValidator<ListMyPokemonQuery, ListMyPokemonQueryValidator>();
        services.AddQuery<ListMyPokemonQuery, PagedResponse<PokemonResponse>, ListMyPokemonHandler>();
        services.AddValidator<ListPlayerPokemonQuery, ListPlayerPokemonQueryValidator>();
        services.AddQuery<ListPlayerPokemonQuery, PagedResponse<PokemonResponse>, ListPlayerPokemonHandler>();
        services.AddCommand<RenamePokemonCommand, Success, RenamePokemonHandler>();
        services.AddCommand<LearnMovesCommand, Success, LearnMovesHandler>();
        services.AddCommand<ReleasePokemonCommand, Success, ReleasePokemonHandler>();
        services.AddCommand<GiftPokemonCommand, Success, GiftPokemonHandler>();
        services.AddQuery<ListGiftsQuery, GiftResponse[], ListGiftsHandler>();

        services.AddInTransactionHandler<PokemonGifted, MarkGiftedSpeciesCaughtHandler>();
        services.AddOutboxHandler<PokemonGifted, NotifyGiftHandler>();
    }
}
