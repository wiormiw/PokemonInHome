namespace PokemonInHome.Application.Chats.GetMessages;

public sealed record MessageResponse(Guid Id, string From, string? Text, ShownPokemonResponse? Pokemon, DateTimeOffset At);
