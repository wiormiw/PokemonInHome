using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace PokemonInHome.Phone.Pages;

public sealed partial class PickModel(Game game, string head, string line, int max, string? trainer, IReadOnlyList<Guid> last) : Model(game)
{
    private readonly TaskCompletionSource<IReadOnlyList<Kin>?> _answer = new();
    private readonly List<Kin> _team = [];

    public Kins Kins { get; } = new(game, trainer);

    public string Head { get; } = head;

    public string Line { get; } = line;

    public Task<IReadOnlyList<Kin>?> Answer => _answer.Task;

    public string GoText => max == 1 || _team.Count == 0 ? "Choose" : $"Go with {_team.Count}";

    public bool HasTeam => _team.Count > 0;

    [ObservableProperty]
    public partial Kin? Touched { get; set; }

    public override bool Wants(string news) => false;

    public override async Task LoadAsync()
    {
        await Kins.ReadAgainAsync();
        // The team of the last battle, as far as it is on the first page.
        foreach (var id in last.Take(max))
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
            if (max == 1) Forget();
            if (_team.Count == max) return;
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
