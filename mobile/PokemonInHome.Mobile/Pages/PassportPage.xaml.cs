namespace PokemonInHome.Phone.Pages;

public partial class PassportPage : GamePage
{
    public PassportPage(Game game) : base(new PassportModel(game)) => InitializeComponent();

    /// <summary>Back does nothing while the stamp dries and the trip starts.</summary>
    protected override bool OnBackButtonPressed() => Model.IsBusy || base.OnBackButtonPressed();

    private async void Stamp(object? sender, EventArgs e)
    {
        if (sender is not Border { BindingContext: Visa { IsFresh: true } } stamp) return;
        (stamp.Scale, stamp.Opacity) = (2, 0);
        await Task.WhenAll(stamp.ScaleToAsync(1, 320, Easing.CubicIn), stamp.FadeToAsync(1, 200));
        Model.Game.Engine.Sound("shut");
        HapticFeedback.Default.Perform(HapticFeedbackType.LongPress);
    }
}
