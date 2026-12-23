namespace PokemonInHome.Phone.Pages;

public partial class SettingsPage : GamePage
{
    public SettingsPage(Game game) : base(new SettingsModel(game)) => InitializeComponent();
}
