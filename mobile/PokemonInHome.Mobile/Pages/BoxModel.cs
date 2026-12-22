using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace PokemonInHome.Phone.Pages;

public sealed partial class BoxModel(Game game) : Model(game)
{
    public Kins Kins { get; } = new(game);

    [ObservableProperty]
    public partial string Count { get; set; } = "";

    [ObservableProperty]
    public partial Kin? Chosen { get; set; }

    public override bool Wants(string news) => news is "Connected" or "TradeCompleted" or "GiftReceived" or "PokedexChanged";

    public override async Task LoadAsync()
    {
        await Kins.ReadAgainAsync();
        Count = Kins.Total switch { 0 => "Nobody lives here yet. Catch your first one", 1 => "One Pokémon lives here", var many => $"{many} Pokémon live here" };
    }

    [RelayCommand]
    private Task MoreAsync() => RunAsync(Kins.MoreAsync);

    async partial void OnChosenChanged(Kin? value)
    {
        if (value is null) return;
        Chosen = null;
        await Shell.Current.GoToAsync("pokemon", new ShellNavigationQueryParameters { ["one"] = value.One });
    }
}
