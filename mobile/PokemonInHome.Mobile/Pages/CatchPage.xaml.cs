namespace PokemonInHome.Phone.Pages;

public partial class CatchPage : GamePage
{
    public CatchPage(Game game, Encounters encounters) : base(new CatchModel(game, encounters))
    {
        InitializeComponent();
        var model = (CatchModel)Model;
        model.Appears = AppearAsync;
        model.Throws = ThrowAsync;
        model.Ends = EndAsync;
    }

    private async Task AppearAsync()
    {
        Ball.IsVisible = false;
        Wild.Opacity = 0;
        Wild.Scale = .6;
        await Task.WhenAll(Wild.FadeToAsync(1, 160), Wild.ScaleToAsync(1, 280, Easing.CubicOut));
    }

    /// <summary>The ball flies, closes and waits for the answer.</summary>
    private async Task ThrowAsync()
    {
        Model.Game.Engine.Sound("throw");
        (Ball.TranslationX, Ball.TranslationY, Ball.Rotation, Ball.Scale, Ball.Opacity, Ball.IsVisible) = (0, 0, 0, 1, 1, true);
        var up = -(Field.Height / 2) + 130;
        await Task.WhenAll(Ball.TranslateToAsync(0, up, 420, Easing.CubicOut), Ball.RotateToAsync(540, 420), Ball.ScaleToAsync(.8, 420));
        Model.Game.Engine.Sound("shut");
        await Wild.ScaleToAsync(0, 180, Easing.CubicIn);
        for (var i = 0; i < 2; i++)
        {
            Model.Game.Engine.Sound("wobble");
            await Ball.RotateToAsync(565, 130);
            await Ball.RotateToAsync(515, 190);
            await Ball.RotateToAsync(540, 130);
        }
    }

    private async Task EndAsync(bool isCaught)
    {
        if (isCaught)
        {
            await Ball.ScaleToAsync(1.05, 120);
            await Ball.ScaleToAsync(.8, 160);
            await Task.Delay(500);
            await Ball.FadeToAsync(0, 220);
            Ball.IsVisible = false;
            return;
        }
        Ball.IsVisible = false;
        await Wild.ScaleToAsync(1, 200, Easing.CubicOut);
    }
}
