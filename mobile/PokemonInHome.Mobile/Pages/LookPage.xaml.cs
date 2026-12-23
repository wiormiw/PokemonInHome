namespace PokemonInHome.Phone.Pages;

public partial class LookPage : GamePage
{
    public LookPage(Game game) : base(new LookModel(game)) => InitializeComponent();
}
