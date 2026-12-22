namespace PokemonInHome.Phone.Pages;

public partial class TradesPage : GamePage
{
    public TradesPage(Game game) : base(new TradesModel(game)) => InitializeComponent();
}
