namespace PokemonInHome.Application.Chats.ListChats;

public sealed record FriendChatResponse(string TrainerName, Guid LastMessageId, DateTimeOffset LastMessageAt, bool IsLastMine);
