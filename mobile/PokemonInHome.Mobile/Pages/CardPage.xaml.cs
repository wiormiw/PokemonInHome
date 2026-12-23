namespace PokemonInHome.Phone.Pages;

public partial class CardPage : GamePage
{
    public CardPage(Game game) : base(new CardModel(game)) => InitializeComponent();

    protected override bool IsNight => true;

    /// <summary>The card turns with the finger, like one in the hand.</summary>
    private void Tilt(object? sender, PanUpdatedEventArgs e)
    {
        if (e.StatusType == GestureStatus.Running)
            (Print.RotationY, Print.RotationX, Print.Scale) = (Math.Clamp(e.TotalX / 8, -22, 22), Math.Clamp(-e.TotalY / 10, -18, 18), 1.03);
        else if (e.StatusType is GestureStatus.Completed or GestureStatus.Canceled)
            _ = Task.WhenAll(Print.RotateYToAsync(0, 380, Easing.CubicOut), Print.RotateXToAsync(0, 380, Easing.CubicOut), Print.ScaleToAsync(1, 380, Easing.CubicOut));
    }
}
