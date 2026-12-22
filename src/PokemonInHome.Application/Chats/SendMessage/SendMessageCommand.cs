using PokemonInHome.Application.Abstractions.Messaging;
using PokemonInHome.Application.Common;

namespace PokemonInHome.Application.Chats.SendMessage;

public sealed record SendMessageCommand(ChatTarget Chat, string? Text, Guid? PokemonId) : ICommand<IdResponse>;
