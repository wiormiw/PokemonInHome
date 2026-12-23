namespace PokemonInHome.Phone.Pages;

public partial class PassportPage : GamePage
{
    public PassportPage(Game game) : base(new PassportModel(game)) => InitializeComponent();
}
