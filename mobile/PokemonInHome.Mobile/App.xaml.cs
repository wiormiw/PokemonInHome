using PokemonInHome.Phone.Pages;

namespace PokemonInHome.Phone;

public partial class App : Application
{
    private readonly IServiceProvider _services;

    public App(IServiceProvider services, Game game)
    {
        InitializeComponent();
        _services = services;
        game.Api.SignedOut += () => MainThread.BeginInvokeOnMainThread(async () =>
        {
            await game.LeaveAsync();
            Show<SignInPage>();
        });
    }

    protected override Window CreateWindow(IActivationState? activationState) => new(_services.GetRequiredService<SignInPage>()) { Title = "Pokémon in Home" };

    /// <summary>The door and the game are two worlds: Back never goes from one to the other.</summary>
    public void Show<T>() where T : Page => Windows[0].Page = _services.GetRequiredService<T>();
}
