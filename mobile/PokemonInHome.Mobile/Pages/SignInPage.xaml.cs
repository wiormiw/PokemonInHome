namespace PokemonInHome.Phone.Pages;

public partial class SignInPage : GamePage
{
    public SignInPage(Game game) : base(new SignInModel(game)) => InitializeComponent();

    protected override void OnAppearing()
    {
        base.OnAppearing();
        // The only screen without a dark bar behind the clock.
        var isLight = Application.Current!.RequestedTheme != AppTheme.Dark;
        MainActivity.Bars(isClockDark: isLight, areButtonsDark: isLight);
    }
}
