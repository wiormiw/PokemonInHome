namespace PokemonInHome.Phone;

/// <summary>Something is on its way: the ball rolls. It only shows after a moment, so quick answers do not flicker.</summary>
public sealed class BusyBall : Image
{
    public static readonly BindableProperty IsRollingProperty = BindableProperty.Create(nameof(IsRolling), typeof(bool), typeof(BusyBall), false, propertyChanged: (view, _, _) => ((BusyBall)view).Roll());

    public BusyBall()
    {
        Source = "ball.png";
        Opacity = 0;
        InputTransparent = true;
    }

    public bool IsRolling
    {
        get => (bool)GetValue(IsRollingProperty);
        set => SetValue(IsRollingProperty, value);
    }

    private async void Roll()
    {
        this.AbortAnimation("roll");
        Opacity = 0;
        if (!IsRolling) return;
        await Task.Delay(300);
        if (!IsRolling) return;
        Opacity = 1;
        new Animation(value => Rotation = value, -40, 40, Easing.SinInOut).Commit(this, "roll", length: 420, repeat: () => IsRolling);
    }
}
