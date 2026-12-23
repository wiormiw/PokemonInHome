using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace PokemonInHome.Phone.Pages;

public sealed partial class PickModel : Model
{
    private readonly int _max;
    private readonly IReadOnlyList<Guid> _last;
    private readonly TaskCompletionSource<IReadOnlyList<Kin>?> _answer = new();
    private readonly List<Kin> _team = [];

    public PickModel(Game game, string head, string line, int max, string? trainer, IReadOnlyList<Guid>? last) : base(game)
    {
        (Head, Line, _max, _last) = (head, line, max, last ?? []);
        // The server puts the last team first, so all of it is on the first page.
        Kins = new Kins(this, trainer, isForBattle: last is not null);
    }

    public Kins Kins { get; }

    public string Head { get; }

    public string Line { get; }

    public Task<IReadOnlyList<Kin>?> Answer => _answer.Task;

    public string GoText => _max == 1 || _team.Count == 0 ? "Choose" : $"Go with {_team.Count}";

    public bool HasTeam => _team.Count > 0;

    [ObservableProperty]
    public partial Kin? Touched { get; set; }

    public override bool Wants(string news) => false;

    public override async Task LoadAsync()
    {
        await Kins.ReadAgainAsync();
        if (_team.Count > 0) return;
        foreach (var id in _last.Take(_max))
            if (Kins.All.FirstOrDefault(one => one.One.Id == id) is { } one) _team.Add(one);
        Count();
    }

    partial void OnTouchedChanged(Kin? value)
    {
        if (value is null) return;
        // So the same one can be touched again.
        Touched = null;
        if (!_team.Remove(value))
        {
            if (_max == 1) Forget();
            if (_team.Count == _max) return;
            _team.Add(value);
        }
        value.Place = 0;
        Count();
    }

    private void Forget()
    {
        foreach (var one in _team) one.Place = 0;
        _team.Clear();
    }

    private void Count()
    {
        for (var i = 0; i < _team.Count; i++) _team[i].Place = i + 1;
        OnPropertyChanged(nameof(GoText));
        OnPropertyChanged(nameof(HasTeam));
    }

    [RelayCommand]
    private Task MoreAsync() => RunAsync(Kins.MoreAsync);

    [RelayCommand]
    private void Back() => _answer.TrySetResult(null);

    [RelayCommand]
    private void Go() => _answer.TrySetResult(_team);
}
