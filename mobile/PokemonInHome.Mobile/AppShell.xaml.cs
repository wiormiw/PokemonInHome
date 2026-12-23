using PokemonInHome.Phone.Pages;

namespace PokemonInHome.Phone;

public partial class AppShell : Shell
{
    private readonly MenuModel _menu;
    private readonly Engine _engine;

    static AppShell()
    {
        Routing.RegisterRoute("pokemon", typeof(PokemonPage));
        Routing.RegisterRoute("chat", typeof(ChatPage));
        Routing.RegisterRoute("battle", typeof(BattlePage));
        Routing.RegisterRoute("battlelog", typeof(BattleLogPage));
        Routing.RegisterRoute("trade", typeof(TradePage));
        Routing.RegisterRoute("card", typeof(CardPage));
        Routing.RegisterRoute("pokedex", typeof(PokedexPage));
        Routing.RegisterRoute("passport", typeof(PassportPage));
        Routing.RegisterRoute("look", typeof(LookPage));
        Routing.RegisterRoute("settings", typeof(SettingsPage));
        Routing.RegisterRoute("blocked", typeof(BlockedPage));
    }

    public AppShell(Game game)
    {
        InitializeComponent();
        (_engine, _menu) = (game.Engine, new MenuModel(game));
        ((View)FlyoutContent).BindingContext = _menu;
        // A new trainer chooses how to look before the first step outside, like in the browser.
        Loaded += async (_, _) =>
        {
            if (game.Me.Look is null) await GoToAsync("look");
        };
    }

    protected override void OnPropertyChanged(string? propertyName = null)
    {
        base.OnPropertyChanged(propertyName);
        if (propertyName != nameof(FlyoutIsPresented) || _menu is null) return;
        _engine.Sound(FlyoutIsPresented ? "open" : "close");
        if (FlyoutIsPresented) _ = _menu.ReadAsync();
    }

    protected override void OnNavigated(ShellNavigatedEventArgs args)
    {
        base.OnNavigated(args);
        if (args.Source is ShellNavigationSource.ShellSectionChanged) _engine?.Sound("press");
        else if (args.Source is ShellNavigationSource.Pop) _engine?.Sound("close");
    }
}
