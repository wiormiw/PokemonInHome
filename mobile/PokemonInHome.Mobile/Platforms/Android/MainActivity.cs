using Android.App;
using Android.Content.PM;
using AndroidX.Core.View;

namespace PokemonInHome.Phone;

[Activity(Theme = "@style/Maui.SplashTheme", MainLauncher = true, LaunchMode = LaunchMode.SingleTop, ConfigurationChanges = ConfigChanges.ScreenSize | ConfigChanges.Orientation | ConfigChanges.UiMode | ConfigChanges.ScreenLayout | ConfigChanges.SmallestScreenSize | ConfigChanges.Density)]
public class MainActivity : MauiAppCompatActivity
{
    /// <summary>The clock and the three buttons of Android are dark on a light screen, and light on a dark one.</summary>
    public static void Bars(bool isClockDark, bool areButtonsDark)
    {
        if (Platform.CurrentActivity?.Window is not { } window) return;
        var bars = WindowCompat.GetInsetsController(window, window.DecorView)!;
        (bars.AppearanceLightStatusBars, bars.AppearanceLightNavigationBars) = (isClockDark, areButtonsDark);
    }
}
