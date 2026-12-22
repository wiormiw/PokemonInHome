namespace PokemonInHome.Phone.Pages;

public partial class BoxPage : GamePage
{
    public BoxPage(Game game) : base(new BoxModel(game)) => InitializeComponent();
}
