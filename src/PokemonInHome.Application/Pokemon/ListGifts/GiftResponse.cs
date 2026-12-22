namespace PokemonInHome.Application.Pokemon.ListGifts;

/// <summary>A Pokémon that somebody gave to me. The id is of the gift: the same Pokémon can come twice.</summary>
public sealed record GiftResponse(Guid Id, string From, int SpeciesId, bool IsShiny, DateTimeOffset At);
