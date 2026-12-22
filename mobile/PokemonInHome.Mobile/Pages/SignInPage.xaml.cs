namespace PokemonInHome.Phone.Pages;

public partial class SignInPage : GamePage
{
    public SignInPage(Game game) : base(new SignInModel(game)) => InitializeComponent();
}
