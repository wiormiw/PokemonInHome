using PokemonInHome.Application.Events;
using PokemonInHome.Application.Realtime;
using PokemonInHome.Domain.Players;

namespace PokemonInHome.Application.Friends.OnFriendshipChanged;

internal sealed class NotifyFriendsHandler(IGameNotifier notifier) : IOutboxHandler<FriendshipChanged>
{
    public async Task Handle(FriendshipChanged domainEvent, CancellationToken cancellationToken)
    {
        await notifier.FriendsChanged(new PlayerId(domainEvent.FirstId), cancellationToken);
        await notifier.FriendsChanged(new PlayerId(domainEvent.SecondId), cancellationToken);
    }
}
