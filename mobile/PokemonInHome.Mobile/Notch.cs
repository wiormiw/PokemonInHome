using Microsoft.Maui.Controls.Shapes;

namespace PokemonInHome.Phone;

/// <summary>A box with stepped corners, for the cards and the sheets.</summary>
public sealed class Notch : Shape, IShape
{
    private const float Step = 5;

    public override PathF GetPath() => ((IShape)this).PathForBounds(new Rect(0, 0, Width, Height));

    PathF IShape.PathForBounds(Rect bounds)
    {
        var (l, t, r, b) = ((float)bounds.Left, (float)bounds.Top, (float)bounds.Right, (float)bounds.Bottom);
        var path = new PathF(l + Step, t);
        foreach (var (x, y) in ((float, float)[])[(r - Step, t), (r - Step, t + Step), (r, t + Step), (r, b - Step), (r - Step, b - Step), (r - Step, b), (l + Step, b), (l + Step, b - Step), (l, b - Step), (l, t + Step), (l + Step, t + Step)]) path.LineTo(x, y);
        path.Close();
        return path;
    }
}
