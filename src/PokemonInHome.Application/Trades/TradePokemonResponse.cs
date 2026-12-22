using PokemonInHome.Application.Pokemon;

namespace PokemonInHome.Application.Trades;

public sealed record TradePokemonResponse(Guid Id, int SpeciesId, string? Nickname, int Level, IvsResponse Ivs, bool IsShiny);
