using PokemonInHome.Domain.Abstractions;
using PokemonInHome.Domain.Players;
using PokemonInHome.Domain.Results;
using PokemonInHome.Domain.Species;

namespace PokemonInHome.Domain.Battles;

/// <summary>
/// A battle between two players. Both choose an action in secret. When both chose, the turn runs: first the switches, then the attacks.
/// Each phase has a <see cref="Deadline"/>, so a player who leaves cannot keep the Pokémon of the other one in the battle.
/// </summary>
public sealed class Battle : AggregateRoot<BattleId>
{
    private readonly List<Fighter> _fighters = [];

    private Battle() { }

    public PlayerId ChallengerId { get; private init; }

    public PlayerId OpponentId { get; private init; }

    public BattleState State { get; private set; }

    /// <summary>From 1. It is 0 before the start.</summary>
    public int Turn { get; private set; }

    public DateTimeOffset Deadline { get; private set; }

    public int ChallengerSlot { get; private set; } = 1;

    public int OpponentSlot { get; private set; } = 1;

    public BattleAction? ChallengerAction { get; private set; }

    public BattleAction? OpponentAction { get; private set; }

    /// <summary>Null after a draw.</summary>
    public PlayerId? WinnerId { get; private set; }

    /// <summary>What happened in the last turn.</summary>
    public IReadOnlyList<TurnEvent> LastTurn { get; private set; } = [];

    public IReadOnlyList<Fighter> Fighters => _fighters;

    public static Result<Battle> Challenge(PlayerId challenger, PlayerId opponent, IReadOnlyList<Fighter> team, DateTimeOffset now)
    {
        if (challenger == opponent) return ValidationError.For("opponent", "You cannot fight against yourself.");
        if (InvalidTeam(team) is { } invalid) return invalid;

        var battle = new Battle
        {
            Id = BattleId.New(),
            ChallengerId = challenger,
            OpponentId = opponent,
            State = BattleState.Pending,
            Deadline = now + BattleRules.ChallengeTime,
        };
        battle.Join(team, isChallenger: true);
        battle.Raise(new BattleChallenged(battle.Id.Value, challenger.Value, opponent.Value));
        return battle;
    }

    public Result<Success> Accept(PlayerId by, IReadOnlyList<Fighter> team, DateTimeOffset now)
    {
        if (State != BattleState.Pending || now >= Deadline) return BattleErrors.NotPending;
        if (by != OpponentId) return BattleErrors.NotAllowed;
        if (InvalidTeam(team) is { } invalid) return invalid;

        Join(team, isChallenger: false);
        State = BattleState.Active;
        Turn = 1;
        Deadline = now + BattleRules.TurnTime;
        Changed();
        return Success.Value;
    }

    /// <summary>The opponent says no, or the challenger takes it back.</summary>
    public Result<Success> Decline()
    {
        if (State != BattleState.Pending) return BattleErrors.NotPending;
        State = BattleState.Declined;
        Changed();
        return Success.Value;
    }

    /// <summary>The turn is the one that the player sees, so a late or repeated request does not count for the next one.</summary>
    public Result<Success> Choose(PlayerId by, int turn, BattleAction action, Random random, DateTimeOffset now)
    {
        if (State != BattleState.Active) return BattleErrors.NotActive;
        if (turn != Turn) return BattleErrors.WrongTurn(Turn);
        if (now >= Deadline) return BattleErrors.TooLate;
        var isChallenger = by == ChallengerId;
        if ((isChallenger ? ChallengerAction : OpponentAction) is not null) return BattleErrors.AlreadyChosen;
        if (action == BattleAction.Auto) action = BestAttack(isChallenger);
        if (!IsPossible(isChallenger, action)) return BattleErrors.MoveNotPossible;

        if (isChallenger) ChallengerAction = action;
        else OpponentAction = action;
        if (ChallengerAction is { } first && OpponentAction is { } second) Run(first, second, random, now);
        return Success.Value;
    }

    public Result<Success> Forfeit(PlayerId by)
    {
        if (State != BattleState.Active) return BattleErrors.NotActive;
        Finish(by == ChallengerId ? OpponentId : ChallengerId);
        return Success.Value;
    }

    /// <summary>Ends a challenge or a turn whose time is over. The player who did choose wins. Nobody chose: a draw.</summary>
    public void TimeOut(DateTimeOffset now)
    {
        if (now < Deadline) return;
        if (State == BattleState.Pending)
        {
            State = BattleState.Expired;
            Changed();
        }
        else if (State == BattleState.Active)
        {
            Finish(ChallengerAction is not null ? ChallengerId : OpponentAction is not null ? OpponentId : null);
        }
    }

    public IReadOnlyList<Fighter> TeamOf(PlayerId player) => [.. Team(player == ChallengerId)];

    public int ActiveSlotOf(PlayerId player) => player == ChallengerId ? ChallengerSlot : OpponentSlot;

    private void Run(BattleAction challenger, BattleAction opponent, Random random, DateTimeOffset now)
    {
        List<TurnEvent> events = [];
        if (SlotOf(challenger) is { } mine) Enter(true, mine, events);
        if (SlotOf(opponent) is { } theirs) Enter(false, theirs, events);

        // The attack belongs to the Pokémon that is here now. When it faints first, the next one does not attack for it.
        var attacks = new[] { (IsChallenger: true, Action: challenger), (IsChallenger: false, Action: opponent) }
            .Where(one => SlotOf(one.Action) is null)
            .Select(one => (one.Action, Attacker: ActiveFighter(one.IsChallenger), Tie: random.NextDouble()))
            .OrderByDescending(one => one.Action == BattleAction.Quick).ThenByDescending(one => one.Attacker.Speed).ThenBy(one => one.Tie)
            .ToList();
        foreach (var (action, attacker, _) in attacks)
        {
            if (!attacker.HasFainted && State == BattleState.Active) Attack(attacker, action, random, events);
        }

        LastTurn = events;
        if (State != BattleState.Active) return;
        if (Turn == BattleRules.MaxTurns)
        {
            Finish(null);
            return;
        }
        Turn++;
        (ChallengerAction, OpponentAction) = (null, null);
        Deadline = now + BattleRules.TurnTime;
        Changed();
    }

    /// <summary>The quick attack when it surely ends it, because it comes first and always hits. Else the one with the most damage on average.</summary>
    private BattleAction BestAttack(bool isChallenger)
    {
        var (attacker, target) = (ActiveFighter(isChallenger), ActiveFighter(!isChallenger));
        if (DamageOf(BattleAction.Quick, roll: 0) >= target.Hp) return BattleAction.Quick;
        return new[] { BattleAction.Primary, BattleAction.Secondary, BattleAction.Quick }
            .Where(action => IsPossible(isChallenger, action))
            .MaxBy(action => DamageOf(action, roll: 0.5) * (action == BattleAction.Quick ? 1 : BattleRules.StrongAccuracy));

        int DamageOf(BattleAction action, double roll)
        {
            var type = TypeOf(attacker, action);
            return BattleRules.Damage(attacker, target, type, PowerOf(action), TypeChart.Effectiveness(type, target.Type1, target.Type2), roll);
        }
    }

    private static PokemonType TypeOf(Fighter attacker, BattleAction action) => action switch
    {
        BattleAction.Primary => attacker.Type1,
        BattleAction.Secondary => attacker.Type2!.Value,
        _ => PokemonType.Normal,
    };

    private static int PowerOf(BattleAction action) => action == BattleAction.Quick ? BattleRules.QuickPower : BattleRules.StrongPower;

    private void Attack(Fighter attacker, BattleAction action, Random random, List<TurnEvent> events)
    {
        var target = ActiveFighter(!attacker.IsChallenger);
        var type = TypeOf(attacker, action);
        if (action != BattleAction.Quick && random.NextDouble() >= BattleRules.StrongAccuracy)
        {
            events.Add(new TurnEvent(TurnEventKind.Attack, attacker.IsChallenger, attacker.Slot, type, Missed: true));
            return;
        }

        var effectiveness = TypeChart.Effectiveness(type, target.Type1, target.Type2);
        var damage = BattleRules.Damage(attacker, target, type, PowerOf(action), effectiveness, random.NextDouble());
        target.Take(damage);
        events.Add(new TurnEvent(TurnEventKind.Attack, attacker.IsChallenger, attacker.Slot, type, damage, effectiveness));
        if (!target.HasFainted) return;

        events.Add(new TurnEvent(TurnEventKind.Faint, target.IsChallenger, target.Slot));
        if (Team(target.IsChallenger).FirstOrDefault(one => !one.HasFainted) is { } next) Enter(target.IsChallenger, next.Slot, events);
        else Finish(attacker.IsChallenger ? ChallengerId : OpponentId);
    }

    private void Enter(bool isChallenger, int slot, List<TurnEvent> events)
    {
        if (isChallenger) ChallengerSlot = slot;
        else OpponentSlot = slot;
        events.Add(new TurnEvent(TurnEventKind.Switch, isChallenger, slot));
    }

    private bool IsPossible(bool isChallenger, BattleAction action) => action switch
    {
        BattleAction.Secondary => ActiveFighter(isChallenger).Type2 is not null,
        _ when SlotOf(action) is { } slot => ActiveFighter(isChallenger).Slot != slot && Team(isChallenger).Any(one => one.Slot == slot && !one.HasFainted),
        _ => true,
    };

    private void Finish(PlayerId? winner)
    {
        State = BattleState.Finished;
        WinnerId = winner;
        Changed();
    }

    private void Changed() => Raise(new BattleChanged(Id.Value, ChallengerId.Value, OpponentId.Value));

    private void Join(IReadOnlyList<Fighter> team, bool isChallenger)
    {
        for (var i = 0; i < team.Count; i++) team[i].Join(Id, isChallenger, slot: i + 1);
        _fighters.AddRange(team);
    }

    private IEnumerable<Fighter> Team(bool isChallenger) => _fighters.Where(one => one.IsChallenger == isChallenger).OrderBy(one => one.Slot);

    private Fighter ActiveFighter(bool isChallenger) => Team(isChallenger).Single(one => one.Slot == (isChallenger ? ChallengerSlot : OpponentSlot));

    private static int? SlotOf(BattleAction action) => action switch
    {
        BattleAction.SwitchTo1 => 1,
        BattleAction.SwitchTo2 => 2,
        BattleAction.SwitchTo3 => 3,
        _ => null,
    };

    private static ValidationError? InvalidTeam(IReadOnlyList<Fighter> team) =>
        team.Count is 0 or > BattleRules.MaxTeam || team.DistinctBy(one => one.PokemonId).Count() != team.Count
            ? ValidationError.For("pokemonIds", $"Choose 1 to {BattleRules.MaxTeam} different Pokémon.")
            : null;
}
