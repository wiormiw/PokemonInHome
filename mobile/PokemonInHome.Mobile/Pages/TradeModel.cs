using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace PokemonInHome.Phone.Pages;

public sealed partial class TradeModel(Game game) : Model(game), IQueryAttributable
{
    private Trade _one = null!;

    [ObservableProperty]
    public partial string Head { get; set; } = "";

    [ObservableProperty]
    public partial string Line { get; set; } = "";

    [ObservableProperty]
    public partial IReadOnlyList<TradeSide> Sides { get; set; } = [];

    [ObservableProperty]
    public partial bool IsOpen { get; set; }

    /// <summary>I can say yes.</summary>
    [ObservableProperty, NotifyPropertyChangedFor(nameof(NoText))]
    public partial bool IsAsked { get; set; }

    public string NoText => IsAsked ? "No, thank you" : "Take it back";

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        _one = (Trade)query["trade"];
        Show(caught: null);
    }

    public override bool Wants(string news) => news is "Connected" or "TradeCompleted" or "TradeClosed";

    public override async Task LoadAsync()
    {
        var trades = Game.Api.GetAsync<Trades>("/trades");
        var pokedex = Game.Api.GetAsync<Pokedex>("/pokedex");
        await Task.WhenAll(trades, pokedex);
        _one = trades.Result.Open.Concat(trades.Result.Closed).FirstOrDefault(one => one.Id == _one.Id) ?? _one;
        Show(pokedex.Result.Entries.Where(one => one.CaughtAt is not null).Select(one => one.SpeciesId).ToHashSet());
    }

    private bool IsMine => _one.Proposer == Game.Me.TrainerName;

    private (string Other, ShownPokemon Get, ShownPokemon Give) Sorted => IsMine ? (_one.Recipient, _one.Requested, _one.Offered) : (_one.Proposer, _one.Offered, _one.Requested);

    private void Show(HashSet<int>? caught)
    {
        var (other, get, give) = Sorted;
        IsOpen = _one.State == "Open";
        IsAsked = IsOpen && !IsMine;
        var isDone = _one.State == "Accepted";
        (Head, Line) = _one.State switch
        {
            "Open" => IsMine ? ($"You asked {other}", $"{other} did not answer yet") : ($"{other} asks you", "Both change their home at once"),
            "Accepted" => ("The trade is done", $"You and {other} both said yes"),
            "Cancelled" => ("Called off", "Nobody gave anything"),
            _ => ("No trade", IsMine ? $"{other} said no" : "You said no"),
        };
        Sides = [SideOf(isDone ? "You got" : "You get", get, isOpen: IsOpen, caught), SideOf(isDone ? "You gave" : "You give", give, isOpen: false, caught)];
    }

    private TradeSide SideOf(string head, ShownPokemon one, bool isOpen, HashSet<int>? caught)
    {
        var species = Game.SpeciesOf(one.SpeciesId);
        return new(head, Sprite.Of(one.SpeciesId, one.IsShiny), Game.NameOf(one.SpeciesId, one.Nickname), $"{(one.IsShiny ? "Shiny, level" : "Level")} {one.Level}", $"{(one.Nickname is null ? "" : $"{species.Name}, ")}{species.Type1}{(species.Type2 is null ? "" : $" and {species.Type2}")}", isOpen && caught?.Contains(one.SpeciesId) == false);
    }

    [RelayCommand]
    private async Task AcceptAsync()
    {
        var (_, get, give) = Sorted;
        if (await Ask.SureAsync($"Give {Game.NameOf(give)}?", $"You get {Game.NameOf(get)} for it, and you cannot undo this", "Trade", Sprite.Of(give.SpeciesId, give.IsShiny), isDanger: false))
            await AnswerAsync("accept", $"{Game.NameOf(get)} is in your box");
    }

    [RelayCommand]
    private Task RefuseAsync() => AnswerAsync(IsMine ? "cancel" : "reject", IsMine ? "You took it back" : $"{Sorted.Other} hears that you said no");

    private async Task AnswerAsync(string how, string words)
    {
        if (await RunAsync(() => Game.Api.PostAsync($"/trades/{_one.Id}/{how}")))
        {
            Game.Engine.Sound(how == "accept" ? "caught" : "close");
            Says.Short(words);
            await Shell.Current.GoToAsync("..");
            return;
        }
        // Somebody else can have been faster.
        var trouble = Trouble;
        await ReadAsync();
        Trouble ??= trouble;
    }
}
