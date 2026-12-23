namespace PokemonInHome.Phone.Pages;

public partial class PokedexPage : GamePage
{
    public PokedexPage(Game game) : base(new PokedexModel(game)) => InitializeComponent();
}
