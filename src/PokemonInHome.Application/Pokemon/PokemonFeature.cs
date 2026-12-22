using PokemonInHome.Application.Common.Paging;
using PokemonInHome.Application.Pipeline;
using PokemonInHome.Application.Pokemon.ListMyPokemon;
using PokemonInHome.Application.Pokemon.ListPlayerPokemon;
using PokemonInHome.Application.Pokemon.RenamePokemon;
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
    }
}
