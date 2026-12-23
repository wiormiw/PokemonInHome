using Android.Content.Res;
using Android.Widget;
using Button = Microsoft.Maui.Controls.Button;
using Microsoft.Maui.Handlers;
using Microsoft.Maui.Platform;

namespace PokemonInHome.Phone;

/// <summary>Buttons and fields with the frames of the game, instead of the ones of Android. Each button also makes its sound.</summary>
internal static class Frames
{
    private static readonly Color Edge = Color.FromArgb("#10261f");
    private static readonly Color DarkEdge = Color.FromArgb("#07130f");

    public static void Use()
    {
        foreach (var what in (string[])[nameof(IView.Background), nameof(IView.IsEnabled), nameof(IButtonStroke.CornerRadius)])
            ButtonHandler.Mapper.AppendToMapping(what, (handler, view) => Frame(handler.PlatformView, view));
        foreach (var what in (string[])[nameof(IView.Background), nameof(ITextStyle.TextColor)])
            EntryHandler.Mapper.AppendToMapping(what, (handler, _) => Frame(handler.PlatformView));
    }

    private static Color EdgeNow => Application.Current!.RequestedTheme == AppTheme.Dark ? DarkEdge : Edge;

    private static void Frame(Google.Android.Material.Button.MaterialButton button, IButton view)
    {
        if (view is not Button one) return;
        button.BackgroundTintList = null;
        button.Background = new PixelDrawable((one.BackgroundColor ?? Colors.Transparent).ToPlatform(), EdgeNow.ToPlatform(), Unit(button));
        button.Alpha = one.IsEnabled ? 1 : .55f;
        button.StateListAnimator = null;
        one.Pressed -= Press;
        one.Pressed += Press;
        one.Released -= Release;
        one.Released += Release;
    }

    private static void Frame(EditText field)
    {
        var isDark = Application.Current!.RequestedTheme == AppTheme.Dark;
        field.BackgroundTintList = null;
        field.Background = new PixelDrawable(Color.FromArgb(isDark ? "#18342a" : "#ffffff").ToPlatform(), EdgeNow.ToPlatform(), Unit(field), isField: true);
        var side = (int)field.Context!.ToPixels(16);
        field.SetPadding(side, side / 2, side, side / 2);
        if (OperatingSystem.IsAndroidVersionAtLeast(29)) field.TextCursorDrawable?.SetTintList(ColorStateList.ValueOf(Color.FromArgb(isDark ? "#ffd23f" : "#2f8f63").ToPlatform()));
    }

    private static float Unit(Android.Views.View view) => MathF.Round(view.Context!.ToPixels(2.5));

    private static void Press(object? sender, EventArgs e)
    {
        ((Button)sender!).TranslationY = 3;
        IPlatformApplication.Current!.Services.GetRequiredService<Engine>().Sound("press");
    }

    private static void Release(object? sender, EventArgs e) => ((Button)sender!).TranslationY = 0;
}
