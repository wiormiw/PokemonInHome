using PokemonInHome.Phone.Pages;

namespace PokemonInHome.Phone;

public partial class App : Application
{
    private readonly IServiceProvider _services;
    private readonly Engine _engine;

    public App(IServiceProvider services, Game game)
    {
        InitializeComponent();
        UserAppTheme = (AppTheme)Preferences.Get("theme", 0);
        _services = services;
        _engine = game.Engine;
        game.Api.SignedOut += () => MainThread.BeginInvokeOnMainThread(async () =>
        {
            await game.LeaveAsync();
            Show<SignInPage>();
        });
    }

    protected override Window CreateWindow(IActivationState? activationState)
    {
        var window = new Window(_services.GetRequiredService<StartPage>()) { Title = "Pokémon in Home" };
        window.Activated += (_, _) =>
        {
            _engine.Play();
            Dress();
        };
        // No music from a pocket.
        window.Stopped += (_, _) => _engine.Stop();
        return window;
    }

    public static void SetTheme(AppTheme theme)
    {
        Preferences.Set("theme", (int)theme);
        Current!.UserAppTheme = theme;
        Dress();
    }

    private static void Dress() => (Shell.Current?.CurrentPage as GamePage)?.Dress();

    /// <summary>The door and the game are two worlds: Back never goes from one to the other.</summary>
    public void Show<T>() where T : Page => Windows[0].Page = _services.GetRequiredService<T>();
}
