using PokemonInHome.Application.Abstractions.Messaging;
using PokemonInHome.Application.Common.Paging;

namespace PokemonInHome.Application.Chats.GetMessages;

public sealed record GetMessagesQuery(ChatTarget Chat, int Page, int PageSize) : IQuery<PagedResponse<MessageResponse>>;
