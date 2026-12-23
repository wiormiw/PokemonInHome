using Android.Graphics;
using Android.Views;
using Android.Widget;
using Microsoft.Maui.Platform;

namespace PokemonInHome.Phone;

internal static class Says
{
    private static TextView? _last;

    /// <summary>A few words over any screen, in the look of the game. They are also read aloud for who needs it.</summary>
    public static void Short(string words)
    {
        if (Microsoft.Maui.ApplicationModel.Platform.CurrentActivity?.Window?.DecorView is not ViewGroup window) return;
        (_last?.Parent as ViewGroup)?.RemoveView(_last);
        var context = window.Context!;
        var (side, unit) = ((int)context.ToPixels(18), (float)context.ToPixels(2.5));
        var sign = _last = new TextView(context)
        {
            Text = words,
            Background = new PixelDrawable(Android.Graphics.Color.ParseColor("#ffd23f"), Android.Graphics.Color.ParseColor("#10261f"), unit),
            Typeface = Typeface.CreateFromAsset(context.Assets, "DotGothic16.ttf"),
            Gravity = GravityFlags.Center,
            Alpha = 0,
            TranslationY = -side,
            AccessibilityLiveRegion = AccessibilityLiveRegion.Polite,
        };
        sign.SetTextColor(Android.Graphics.Color.ParseColor("#2a2105"));
        sign.SetTextSize(Android.Util.ComplexUnitType.Sp, 17);
        sign.SetPadding(side, side * 2 / 3, side, side * 2 / 3);
        var top = AndroidX.Core.View.ViewCompat.GetRootWindowInsets(window)?.GetInsets(AndroidX.Core.View.WindowInsetsCompat.Type.SystemBars())?.Top ?? 0;
        var place = new FrameLayout.LayoutParams(ViewGroup.LayoutParams.WrapContent, ViewGroup.LayoutParams.WrapContent, GravityFlags.Top | GravityFlags.CenterHorizontal);
        place.SetMargins(side, top + (int)context.ToPixels(64), side, 0);
        window.AddView(sign, place);
        sign.Animate()!.Alpha(1).TranslationY(0).SetDuration(180);
        sign.PostDelayed(() => sign.Animate()!.Alpha(0).SetDuration(200).WithEndAction(new Java.Lang.Runnable(() => (sign.Parent as ViewGroup)?.RemoveView(sign))), 2800 + (words.Length * 30));
    }
}
