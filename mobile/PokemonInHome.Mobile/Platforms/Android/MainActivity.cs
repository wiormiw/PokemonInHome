using Android.App;
using Android.Content.PM;
using AndroidX.Core.View;

namespace PokemonInHome.Phone;

[Activity(Theme = "@style/Maui.SplashTheme", MainLauncher = true, LaunchMode = LaunchMode.SingleTop, ConfigurationChanges = ConfigChanges.ScreenSize | ConfigChanges.Orientation | ConfigChanges.UiMode | ConfigChanges.ScreenLayout | ConfigChanges.SmallestScreenSize | ConfigChanges.Density)]
public class MainActivity : MauiAppCompatActivity
{
    /// <summary>The clock is dark on the light sign-in screen, and light on the dark bars of the game.</summary>
    public static void Clock(bool isDark)
    {
        if (Platform.CurrentActivity?.Window is not { } window) return;
        var bars = WindowCompat.GetInsetsController(window, window.DecorView)!;
        (bars.AppearanceLightStatusBars, bars.AppearanceLightNavigationBars) = (isDark, isDark);
    }
}
