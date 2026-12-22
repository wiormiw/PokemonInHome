using PokemonInHome.Application.Abstractions.Messaging;

namespace PokemonInHome.Application.Chats.ListChats;

public sealed record ListChatsQuery : IQuery<ChatsResponse>;
