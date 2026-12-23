using PokemonInHome.Application.Abstractions.Messaging;
using PokemonInHome.Application.Common.Paging;

namespace PokemonInHome.Application.Pokemon.ListMyPokemon;

public sealed record ListMyPokemonQuery(int Page, int PageSize, bool ForBattle = false, string? Search = null) : IQuery<PagedResponse<PokemonResponse>>;
