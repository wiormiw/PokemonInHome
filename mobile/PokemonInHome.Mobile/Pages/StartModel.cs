using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace PokemonInHome.Phone.Pages;

/// <summary>Reads the game behind the first scene, so nobody waits longer than the scene takes.</summary>
public sealed partial class StartModel(Game game) : Model(game)
{
    /// <summary>Ends with the scene, or when the player touches it.</summary>
    public TaskCompletionSource Scene { get; } = new();

    /// <summary>There is a session, but no answer.</summary>
    [ObservableProperty]
    public partial bool IsStuck { get; set; }

    public override bool Wants(string news) => false;

    public override async Task LoadAsync()
    {
        IsStuck = false;
        try
        {
            var isIn = await Game.EnterAsync();
            await Scene.Task;
            var app = (App)Application.Current!;
            if (isIn) app.Show<AppShell>();
            else app.Show<SignInPage>();
        }
        catch (ApiException)
        {
            await Scene.Task;
            IsStuck = true;
            throw;
        }
    }

    [RelayCommand]
    private Task AgainAsync() => ReadAsync();

    [RelayCommand]
    private Task LeaveAsync() => Game.Api.SignOutAsync();
}
