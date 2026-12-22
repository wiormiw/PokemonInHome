using PokemonInHome.Application.Events;
using PokemonInHome.Application.Realtime;
using PokemonInHome.Domain.Chats;
using PokemonInHome.Domain.Players;

namespace PokemonInHome.Application.Chats.OnChatChanged;

internal sealed class NotifyChatHandler(IGameNotifier notifier) : IOutboxHandler<ChatChanged>
{
    public Task Handle(ChatChanged domainEvent, CancellationToken cancellationToken) =>
        notifier.ChatChanged([.. domainEvent.PlayerIds.Select(id => new PlayerId(id))], cancellationToken);
}
