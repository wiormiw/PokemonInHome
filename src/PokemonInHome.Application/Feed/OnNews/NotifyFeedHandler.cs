using PokemonInHome.Application.Events;
using PokemonInHome.Application.Friends;
using PokemonInHome.Application.Realtime;
using PokemonInHome.Domain.Feed;
using PokemonInHome.Domain.Players;

namespace PokemonInHome.Application.Feed.OnNews;

internal sealed class NotifyFeedHandler(FriendCircle circle, IGameNotifier notifier) : IOutboxHandler<FeedPosted>
{
    public async Task Handle(FeedPosted domainEvent, CancellationToken cancellationToken)
    {
        PlayerId[] players = domainEvent.OtherPlayerId is { } other
            ? [new PlayerId(domainEvent.PlayerId), new PlayerId(other)]
            : [new PlayerId(domainEvent.PlayerId)];
        await notifier.FeedChanged(await circle.OfAsync(players, cancellationToken), cancellationToken);
    }
}
