using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace PokemonInHome.Phone.Pages;

public sealed partial class BoxModel : Model
{
    public BoxModel(Game game) : base(game)
    {
        Kins = new Kins(this);
        Kins.Changed += Tell;
    }

    public Kins Kins { get; }

    [ObservableProperty]
    public partial string Count { get; set; } = "";

    [ObservableProperty]
    public partial Kin? Chosen { get; set; }

    public override bool Wants(string news) => news is "Connected" or "TradeCompleted" or "GiftReceived" or "PokedexChanged";

    public override Task LoadAsync() => Kins.ReadAgainAsync();

    private void Tell() => Count = Kins.Total switch { 0 => Kins.IsSearching ? "" : "Catch your first one", 1 => Kins.IsSearching ? "One has that name" : "One Pokémon lives here", var many => $"{many} Pokémon {(Kins.IsSearching ? "have that name" : "live here")}" };

    [RelayCommand]
    private Task MoreAsync() => RunAsync(Kins.MoreAsync);

    async partial void OnChosenChanged(Kin? value)
    {
        if (value is null) return;
        Chosen = null;
        await Shell.Current.GoToAsync("pokemon", new ShellNavigationQueryParameters { ["one"] = value.One });
    }
}
