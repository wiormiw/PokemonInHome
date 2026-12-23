namespace PokemonInHome.Phone.Pages;

public partial class SignInPage : GamePage
{
    public SignInPage(Game game) : base(new SignInModel(game)) => InitializeComponent();

    protected override void OnAppearing()
    {
        base.OnAppearing();
        // The only screen without a dark bar behind the clock.
        MainActivity.Clock(isDark: Application.Current!.RequestedTheme != AppTheme.Dark);
    }
}
