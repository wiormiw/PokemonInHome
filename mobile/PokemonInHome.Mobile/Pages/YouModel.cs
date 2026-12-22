using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace PokemonInHome.Phone.Pages;

public sealed partial class YouModel(Game game) : Model(game)
{
    [ObservableProperty]
    public partial string Name { get; set; } = "";

    [ObservableProperty]
    public partial string About { get; set; } = "";

    [ObservableProperty]
    public partial string Dex { get; set; } = "";

    [ObservableProperty]
    public partial IReadOnlyList<Move> Travels { get; set; } = [];

    [ObservableProperty]
    public partial bool IsDeleting { get; set; }

    [ObservableProperty]
    public partial string Password { get; set; } = "";

    public override async Task LoadAsync()
    {
        await Game.ReadMeAsync();
        var me = Game.Me;
        Name = me.TrainerName;
        About = $"Trainer {me.TrainerId / 10_000:0000} {me.TrainerId % 10_000:0000}. From {me.Hometown}, now in {me.Region}";
        var dex = await Game.Api.GetAsync<Pokedex>("/pokedex");
        Dex = $"{dex.Entries.Count(one => one.CaughtAt is not null)} caught and {dex.Entries.Count} seen";
        Travels = [.. SignInModel.Regions.Where(one => one != me.Region && (me.OpenRegions.Contains(one) || me.CanOpenRegion)).Select(one => new Move(me.OpenRegions.Contains(one) ? $"Go to {one}" : $"See {one} for the first time", new AsyncRelayCommand(() => TravelAsync(one))))];
    }

    private async Task TravelAsync(string region)
    {
        if (await RunAsync(async () =>
        {
            await Game.Api.PostAsync("/passport/travel", new TravelRequest(region));
            await LoadAsync();
        })) Says.Short($"Welcome to {region}");
    }

    [RelayCommand]
    private async Task BlockedAsync()
    {
        string[] names = [];
        if (!await RunAsync(async () => names = [.. await Game.Api.GetAsync<List<string>>("/blocks")])) return;
        if (names.Length == 0)
        {
            Says.Short("You blocked nobody");
            return;
        }
        var name = await Screen.DisplayActionSheetAsync("Who can ask you again?", "Cancel", null, names);
        if (names.Contains(name) && await RunAsync(() => Game.Api.DeleteAsync($"/blocks/{Uri.EscapeDataString(name)}"))) Says.Short($"{name} can ask you again");
    }

    [RelayCommand]
    private Task LeaveAsync() => Game.Api.SignOutAsync();

    [RelayCommand]
    private void AskDelete() => IsDeleting = !IsDeleting;

    [RelayCommand]
    private Task DeleteAsync() => RunAsync(async () =>
    {
        await Game.Api.PostAsync("/auth/account/delete", new DeleteAccountRequest(Password));
        await Game.Api.SignOutAsync();
    });
}
