namespace PokemonInHome.Phone.Pages;

public partial class BattlesPage : GamePage
{
    public BattlesPage(Game game) : base(new BattlesModel(game)) => InitializeComponent();
}
