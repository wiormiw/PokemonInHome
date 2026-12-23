using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace PokemonInHome.Phone.Pages;

public sealed partial class BattleModel(Game game) : Model(game), IQueryAttributable
{
    private Guid _id;
    private Battle? _shown;
    private bool _isOn;

    /// <summary>The movement of an attack: from me, and if it did something.</summary>
    public Func<bool, bool, string, Task> Strikes { get; set; } = (_, _, _) => Task.CompletedTask;

    public bool IsAway { get; set; }

    [ObservableProperty]
    public partial Stand? Mine { get; set; }

    [ObservableProperty]
    public partial Stand? Its { get; set; }

    [ObservableProperty]
    public partial string Head { get; set; } = "The battle begins";

    [ObservableProperty]
    public partial string Line { get; set; } = "Everybody fights at level 50";

    [ObservableProperty]
    public partial IReadOnlyList<Move> Moves { get; set; } = [];

    [ObservableProperty]
    public partial string EndText { get; set; } = "Give up";

    public void ApplyQueryAttributes(IDictionary<string, object> query) => _id = (Guid)query["id"];

    public override bool Wants(string news) => news is "Connected" or "BattleChanged";

    public override async Task LoadAsync()
    {
        IsAway = false;
        await ShowAsync(await Game.Api.GetAsync<Battle>($"/battles/{_id}"));
        _ = LookAgainAsync(_shown!);
    }

    /// <summary>The time of a turn ends without a word from anybody, so ask when it is over.</summary>
    private async Task LookAgainAsync(Battle at)
    {
        if (at.State != "Active") return;
        var left = at.Deadline - DateTimeOffset.UtcNow;
        await Task.Delay(TimeSpan.FromSeconds(Math.Clamp(left.TotalSeconds + 1, 3, 120)));
        if (!IsAway && _shown == at) await ReadAsync();
    }

    private bool IsMe(BattleSide side) => side.Trainer == Game.Me.TrainerName;

    private (BattleSide Mine, BattleSide Its) SidesOf(Battle battle) => IsMe(battle.Challenger) ? (battle.Challenger, battle.Opponent) : (battle.Opponent, battle.Challenger);

    private void Draw(Battle battle)
    {
        _shown = battle;
        var (mine, its) = SidesOf(battle);
        (Mine, Its) = (StandOf(mine, isBack: true), StandOf(its, isBack: false));
    }

    private Stand StandOf(BattleSide side, bool isBack)
    {
        var one = BattleRules.ActiveOf(side);
        var left = side.Team.Count(it => it.Hp > 0);
        return new(Game.NameOf(one.SpeciesId), $"{one.Hp} of {one.MaxHp} HP{(one.IsSlowed ? ", slow" : "")}, {left} left", (double)one.Hp / one.MaxHp, Sprite.Of(one.SpeciesId, one.IsShiny, isBack));
    }

    private async Task ShowAsync(Battle next)
    {
        Moves = [];
        if (_shown is { } before && BattleRules.HasNewTurn(before, next))
        {
            foreach (var step in next.LastTurn)
                if (!IsAway) await PlayAsync(step);
        }
        Draw(next);
        var (mine, its) = SidesOf(next);
        if (next.State == "Finished")
        {
            EndText = "Back";
            if (_isOn && next.Winner is not null) Game.Engine.Sound(next.Winner == mine.Trainer ? "won" : "lost");
            _isOn = false;
            Game.Engine.AtPlaceAgain();
            (Head, Line) = next.Winner is null ? ("Nobody won", "You were both too good, or both too slow") : next.Winner == mine.Trainer ? ("You won", "What a fight") : ($"{its.Trainer} won", "Next time it is you");
            return;
        }
        if (!_isOn) Game.Engine.Battle();
        _isOn = true;
        if (mine.Ready)
        {
            (Head, Line) = ("Waiting", $"{its.Trainer} has not chosen yet");
            return;
        }
        (Head, Line) = ($"What will {Mine!.Name} do?", its.Ready ? $"{its.Trainer} chose already" : $"{its.Trainer} is choosing too");
        var active = BattleRules.ActiveOf(mine);
        Moves = [.. BattleRules.MovesOf(mine).Select(action => new Move(WordsOf(action, mine, active), new AsyncRelayCommand(() => ChooseAsync(next.Turn, action)), action.StartsWith("SwitchTo", StringComparison.Ordinal)))];
    }

    private string WordsOf(string action, BattleSide mine, Fighter active)
    {
        if (action.StartsWith("SwitchTo", StringComparison.Ordinal)) return $"Send {Game.NameOf(mine.Team.First(one => action == $"SwitchTo{one.Slot}").SpeciesId)}";
        var (name, hint) = BattleRules.AttackOf(action, Game.SpeciesOf(active.SpeciesId), active.HealsLeft ?? 0);
        return $"{name}\n{hint}";
    }

    private async Task PlayAsync(TurnEvent step)
    {
        var isMine = step.ByChallenger == IsMe(_shown!.Challenger);
        var name = (isMine ? Mine : Its)!.Name;
        var target = (isMine ? Its : Mine)!.Name;
        if (step.Kind == "Attack")
        {
            var isHit = step.Missed != true && step.Effectiveness != 0;
            (Head, Line) = ($"{name} attacks", $"{step.Type}, with all it has");
            await Strikes(isMine, isHit, !isHit ? "miss" : step.Effectiveness > 1 ? "hard" : "hit");
            Line = step.Missed == true ? $"{target} was faster" : step.Effectiveness switch { 0 => $"{step.Type} does nothing to {target}", > 1 => "That one really hurts", < 1 => "It does not feel much of that", _ => Line };
        }
        Draw(BattleRules.Apply(_shown, step));
        if (step.Kind != "Attack") Game.Engine.Sound(step.Kind switch { "Faint" => "faint", "Heal" => "heal", "Slowed" => "slow", _ => "free" });
        (Head, Line) = step.Kind switch
        {
            "Switch" => ($"{(isMine ? Mine : Its)!.Name} comes in", ""),
            "Faint" => ($"{name} is out", ""),
            "Heal" => ($"{name} rests", $"{step.Healed} HP are back"),
            "Slowed" => ($"{name} is slow now", "Until it goes out"),
            _ => (Head, Line),
        };
        await Task.Delay(900);
    }

    private Task ChooseAsync(int turn, string action) => RunAsync(async () =>
    {
        try
        {
            await Game.Api.PostAsync($"/battles/{_id}/actions", new ActionRequest(turn, action));
        }
        finally
        {
            // Also after a lost answer: the server knows if it counted.
            await LoadAsync();
        }
    });

    [RelayCommand]
    private async Task EndAsync()
    {
        if (_shown?.State == "Active")
        {
            if (!await Ask.SureAsync("Give up?", "The other trainer wins this battle", "Give up")) return;
            if (!await RunAsync(() => Game.Api.PostAsync($"/battles/{_id}/forfeit"))) return;
        }
        await Shell.Current.GoToAsync("..");
    }
}
