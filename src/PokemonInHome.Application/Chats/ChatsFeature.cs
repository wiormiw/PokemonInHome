using PokemonInHome.Application.Chats.GetMessages;
using PokemonInHome.Application.Chats.InviteToGroup;
using PokemonInHome.Application.Chats.JoinGroup;
using PokemonInHome.Application.Chats.ListChats;
using PokemonInHome.Application.Chats.OnChatChanged;
using PokemonInHome.Application.Chats.RemoveFromGroup;
using PokemonInHome.Application.Chats.ReportMessage;
using PokemonInHome.Application.Chats.SendMessage;
using PokemonInHome.Application.Chats.StartGroup;
using PokemonInHome.Application.Common;
using PokemonInHome.Application.Common.Paging;
using PokemonInHome.Application.Events;
using PokemonInHome.Application.Pipeline;
using PokemonInHome.Domain.Chats;
using PokemonInHome.Domain.Results;

namespace PokemonInHome.Application.Chats;

internal static class ChatsFeature
{
    public static void AddServices(IServiceCollection services)
    {
        services.AddScoped<ChatDoor>();
        services.AddQuery<ListChatsQuery, ChatsResponse, ListChatsHandler>();
        services.AddValidator<GetMessagesQuery, GetMessagesQueryValidator>();
        services.AddQuery<GetMessagesQuery, PagedResponse<MessageResponse>, GetMessagesHandler>();
        services.AddCommand<SendMessageCommand, IdResponse, SendMessageHandler>();
        services.AddCommand<ReportMessageCommand, Success, ReportMessageHandler>();
        services.AddCommand<StartGroupCommand, IdResponse, StartGroupHandler>();
        services.AddCommand<InviteToGroupCommand, Success, InviteToGroupHandler>();
        services.AddCommand<JoinGroupCommand, Success, JoinGroupHandler>();
        services.AddCommand<RemoveFromGroupCommand, Success, RemoveFromGroupHandler>();
        services.AddOutboxHandler<ChatChanged, NotifyChatHandler>();
    }
}
