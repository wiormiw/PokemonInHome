namespace PokemonInHome.Phone.Pages;

public partial class PokemonPage : GamePage
{
    public PokemonPage(Game game) : base(new PokemonModel(game)) => InitializeComponent();
}
