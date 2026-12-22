namespace PokemonInHome.Phone.Pages;

public partial class FriendsPage : GamePage
{
    public FriendsPage(Game game) : base(new FriendsModel(game)) => InitializeComponent();
}
