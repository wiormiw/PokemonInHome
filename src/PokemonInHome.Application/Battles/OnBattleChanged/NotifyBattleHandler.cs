using PokemonInHome.Application.Events;
using PokemonInHome.Application.Realtime;
using PokemonInHome.Domain.Battles;
using PokemonInHome.Domain.Players;

namespace PokemonInHome.Application.Battles.OnBattleChanged;

internal sealed class NotifyBattleHandler(IGameNotifier notifier) : IOutboxHandler<BattleChallenged>, IOutboxHandler<BattleChanged>
{
    public Task Handle(BattleChallenged domainEvent, CancellationToken cancellationToken) =>
        notifier.BattleChallenged(new PlayerId(domainEvent.OpponentId), domainEvent.BattleId, cancellationToken);

    public async Task Handle(BattleChanged domainEvent, CancellationToken cancellationToken)
    {
        await notifier.BattleChanged(new PlayerId(domainEvent.ChallengerId), domainEvent.BattleId, cancellationToken);
        await notifier.BattleChanged(new PlayerId(domainEvent.OpponentId), domainEvent.BattleId, cancellationToken);
    }
}
