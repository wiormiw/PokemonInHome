using PokemonInHome.Application.Abstractions.Messaging;
using PokemonInHome.Application.Common.Paging;

namespace PokemonInHome.Application.Pokemon.ListPlayerPokemon;

public sealed record ListPlayerPokemonQuery(string TrainerName, int Page, int PageSize, string? Search = null) : IQuery<PagedResponse<PokemonResponse>>;
