namespace PokemonInHome.Phone.Pages;

public partial class TradePage : GamePage
{
    public TradePage(Game game) : base(new TradeModel(game)) => InitializeComponent();
}
