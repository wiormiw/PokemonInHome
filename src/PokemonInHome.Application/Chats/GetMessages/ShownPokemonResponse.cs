namespace PokemonInHome.Application.Chats.GetMessages;

/// <summary>The Pokémon as it is now, from the server and not from the sender.</summary>
public sealed record ShownPokemonResponse(Guid Id, int SpeciesId, string? Nickname, int Level, bool IsShiny, string OriginalTrainer);
