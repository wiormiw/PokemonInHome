namespace PokemonInHome.Application.Chats.ListChats;

/// <summary>The device knows the last message that it showed, so it can mark a chat with a newer one.</summary>
/// <param name="Friends">Only friends with a message in the last 30 days.</param>
/// <param name="Groups">My groups and the invites.</param>
public sealed record ChatsResponse(FriendChatResponse[] Friends, GroupResponse[] Groups);
