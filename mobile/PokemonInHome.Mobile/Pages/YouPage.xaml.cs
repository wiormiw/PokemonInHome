namespace PokemonInHome.Phone.Pages;

public partial class YouPage : GamePage
{
    public YouPage(Game game) : base(new YouModel(game)) => InitializeComponent();
}
