namespace PokemonInHome.Phone;

/// <summary>Green, then yellow, then red. It runs down, so the player sees how much an attack took.</summary>
public sealed class HpBar : GraphicsView, IDrawable
{
    public static readonly BindableProperty PartProperty = BindableProperty.Create(nameof(Part), typeof(double), typeof(HpBar), 1d, propertyChanged: (view, before, after) => ((HpBar)view).Run((double)before, (double)after));

    private double _shown = 1;

    public HpBar()
    {
        Drawable = this;
        HeightRequest = 14;
        InputTransparent = true;
    }

    /// <summary>From 0 to 1.</summary>
    public double Part
    {
        get => (double)GetValue(PartProperty);
        set => SetValue(PartProperty, value);
    }

    public void Draw(ICanvas canvas, RectF dirtyRect)
    {
        const float unit = 2.5f;
        canvas.FillColor = Color.FromArgb("#10261f");
        canvas.FillRectangle(unit, 0, dirtyRect.Width - (2 * unit), dirtyRect.Height);
        canvas.FillRectangle(0, unit, dirtyRect.Width, dirtyRect.Height - (2 * unit));
        canvas.FillColor = Color.FromArgb("#4d5f57");
        canvas.FillRectangle(unit, unit, dirtyRect.Width - (2 * unit), dirtyRect.Height - (2 * unit));
        var width = (float)((dirtyRect.Width - (2 * unit)) * _shown);
        var (body, light) = _shown switch { > .5 => ("#3fb56f", "#8fe0ac"), > .2 => ("#f0b429", "#ffdf8a"), _ => ("#dc4638", "#ff9a8c") };
        canvas.FillColor = Color.FromArgb(body);
        canvas.FillRectangle(unit, unit, width, dirtyRect.Height - (2 * unit));
        canvas.FillColor = Color.FromArgb(light);
        canvas.FillRectangle(unit, unit, width, unit);
    }

    private void Run(double from, double to) => new Animation(value =>
    {
        _shown = value;
        Invalidate();
    }, _shown, to, Easing.CubicOut).Commit(this, "run", length: Math.Abs(from - to) > 0 ? 420u : 1u);
}
