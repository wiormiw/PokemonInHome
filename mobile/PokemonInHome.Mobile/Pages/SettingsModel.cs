using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace PokemonInHome.Phone.Pages;

public sealed partial class SettingsModel(Game game) : Model(game)
{
    /// <summary>In the order of AppTheme: the phone decides, light, dark.</summary>
    public static readonly string[] Themes = ["Like the phone", "Light", "Dark"];

    [ObservableProperty]
    public partial double Music { get; set; } = game.Engine.Music;

    [ObservableProperty]
    public partial double Effects { get; set; } = game.Engine.Effects;

    [ObservableProperty]
    public partial string Theme { get; set; } = Themes[(int)Application.Current!.UserAppTheme];

    [ObservableProperty]
    public partial bool IsDeleting { get; set; }

    [ObservableProperty]
    public partial string Password { get; set; } = "";

    partial void OnMusicChanged(double value) => SetVolume();

    partial void OnEffectsChanged(double value) => SetVolume();

    partial void OnThemeChanged(string value)
    {
        if (Array.IndexOf(Themes, value) is >= 0 and var at) App.SetTheme((AppTheme)at);
    }

    private void SetVolume() => Game.Engine.SetVolume((int)Math.Round(Music), (int)Math.Round(Effects));

    [RelayCommand]
    private void Try() => Game.Engine.Sound("caught");

    [RelayCommand]
    private static Task BlockedAsync() => Shell.Current.GoToAsync("blocked");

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
