using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace PokemonInHome.Phone.Pages;

/// <summary>How the trainer looks. A new player comes here first.</summary>
public sealed partial class LookModel(Game game) : Model(game)
{
    private static readonly string[] Turns = ["down", "left", "up", "right"];

    private readonly bool _isFirst = game.Me.Look is null;
    private Wardrobe? _wardrobe;
    private Dictionary<string, int> _look = [];
    private int _turn;

    public string Title => _isFirst ? "This is you" : "Your look";

    public string Words => _isFirst ? "Your friends meet you like this. You can change it later in your passport" : "Your friends see it too";

    public string GoText => _isFirst ? "Go outside" : "Wear it";

    [ObservableProperty]
    public partial byte[]? Mirror { get; set; }

    [ObservableProperty]
    public partial IReadOnlyList<string> Parts { get; set; } = [];

    [ObservableProperty]
    public partial string? Part { get; set; }

    [ObservableProperty]
    public partial IReadOnlyList<LookTile> Choices { get; set; } = [];

    [ObservableProperty]
    public partial LookTile? Worn { get; set; }

    private WardrobeRow Row => _wardrobe!.Rows.First(one => one.Title == Part);

    /// <summary>What somebody tries on stays when the phone comes back from a lost connection.</summary>
    public override bool Wants(string news) => false;

    public override async Task LoadAsync()
    {
        if (_wardrobe is not null) return;
        _wardrobe = await Game.Engine.WardrobeAsync(Game.Me.TrainerId, Game.Me.Look);
        _look = _wardrobe.Look;
        Parts = [.. _wardrobe.Rows.Select(one => one.Title)];
        Part = Parts[0];
        await ReflectAsync();
    }

    partial void OnPartChanged(string? value)
    {
        if (value is not null) Fill();
    }

    /// <summary>The list says null while it changes its choices.</summary>
    partial void OnWornChanged(LookTile? value)
    {
        if (value is null || _look[Row.Part] == value.At) return;
        _look = new(_look) { [Row.Part] = value.At };
        Game.Engine.Sound("press");
        _ = ReflectAsync();
    }

    private void Fill()
    {
        var row = Row;
        Choices = [.. row.Names.Select((name, i) => new LookTile(i, name, row.Colors?[i]))];
        Worn = Choices[_look[row.Part]];
        if (row.Colors is not null) return;
        foreach (var tile in Choices) _ = TryOnAsync(tile, row.Part);
    }

    private async Task TryOnAsync(LookTile tile, string part) => tile.Drawing = await Game.Engine.ChoiceAsync(_look, part, tile.At);

    private async Task ReflectAsync()
    {
        var (look, turn) = (_look, _turn);
        var mirror = await Game.Engine.MirrorAsync(look, Turns[turn]);
        // A quick finger is one step further by now.
        if (look == _look && turn == _turn && mirror is not null) Mirror = mirror;
    }

    [RelayCommand]
    private Task TurnAsync()
    {
        _turn = (_turn + 1) % Turns.Length;
        return ReflectAsync();
    }

    [RelayCommand]
    private Task SurpriseAsync() => RunAsync(async () =>
    {
        if (_wardrobe is null) return;
        _look = await Game.Engine.RandomLookAsync();
        Fill();
        await ReflectAsync();
    });

    [RelayCommand]
    private Task SaveAsync() => RunAsync(async () =>
    {
        if (_wardrobe is null) return;
        await Game.Api.PutAsync("/passport/look", _look);
        await Game.ReadMeAsync();
        await Shell.Current.GoToAsync("..");
    });
}
