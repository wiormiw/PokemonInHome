namespace PokemonInHome.Phone.Pages;

public partial class BlockedPage : GamePage
{
    public BlockedPage(Game game) : base(new BlockedModel(game)) => InitializeComponent();
}
