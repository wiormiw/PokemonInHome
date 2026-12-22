using PokemonInHome.Phone.Pages;

namespace PokemonInHome.Phone;

public partial class AppShell : Shell
{
    static AppShell()
    {
        Routing.RegisterRoute("pokemon", typeof(PokemonPage));
        Routing.RegisterRoute("chat", typeof(ChatPage));
        Routing.RegisterRoute("battle", typeof(BattlePage));
        Routing.RegisterRoute("you", typeof(YouPage));
    }

    public AppShell() => InitializeComponent();
}
