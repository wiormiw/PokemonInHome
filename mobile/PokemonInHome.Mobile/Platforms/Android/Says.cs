using Android.Widget;

namespace PokemonInHome.Phone;

internal static class Says
{
    /// <summary>A few words over any screen. Android also reads them aloud for who needs it.</summary>
    public static void Short(string words) => Toast.MakeText(Android.App.Application.Context, words, ToastLength.Long)!.Show();
}
