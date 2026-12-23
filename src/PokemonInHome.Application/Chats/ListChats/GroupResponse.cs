namespace PokemonInHome.Application.Chats.ListChats;

/// <summary>The first member can remove others. An invite has no messages before the yes.</summary>
public sealed record GroupResponse(Guid Id, string Name, bool IsInvite, string[] Members, string[] Invited, Guid? LastMessageId, DateTimeOffset? LastMessageAt, bool IsLastMine);
