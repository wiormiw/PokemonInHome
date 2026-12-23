using Android.Graphics;
using Android.Graphics.Drawables;
using RectF = Android.Graphics.RectF;
using AColor = Android.Graphics.Color;
using APaint = Android.Graphics.Paint;
using ARect = Android.Graphics.Rect;

namespace PokemonInHome.Phone;

/// <summary>The frame of the browser game: stepped corners, light from above and a shadow below. A field is the other way around.</summary>
internal sealed class PixelDrawable(AColor fill, AColor edge, float unit, bool isField = false) : Drawable
{
    private readonly APaint _paint = new();

    public override int Opacity => (int)Format.Translucent;

    public override void Draw(Canvas canvas)
    {
        var box = new RectF(Bounds);
        void Dot(float left, float top, float right, float bottom, AColor color)
        {
            _paint.Color = color;
            canvas.DrawRect(left, top, right, bottom, _paint);
        }
        var (l, t, r, b, u) = (box.Left, box.Top, box.Right, box.Bottom, unit);
        Dot(l + u, t, r - u, b, edge);
        Dot(l, t + u, r, b - u, edge);
        Dot(l + (2 * u), t + u, r - (2 * u), b - u, fill);
        Dot(l + u, t + (2 * u), r - u, b - (2 * u), fill);
        Dot(l + (2 * u), t + u, r - (2 * u), t + (2 * u), isField ? Mix(fill, AColor.Black, .22f) : Mix(fill, AColor.White, .5f));
        if (!isField) Dot(l + (2 * u), b - (2 * u), r - (2 * u), b - u, Mix(fill, AColor.Black, .25f));
    }

    public override void SetAlpha(int alpha) => _paint.Alpha = alpha;

    public override void SetColorFilter(ColorFilter? colorFilter) => _paint.SetColorFilter(colorFilter);

    public override bool GetPadding(ARect padding) => false;

    private static AColor Mix(AColor one, AColor other, float part) => new(
        (int)(one.R + ((other.R - one.R) * part)), (int)(one.G + ((other.G - one.G) * part)), (int)(one.B + ((other.B - one.B) * part)));
}
