using Google.Android.Material.Button;
using Microsoft.Maui.Handlers;

namespace PokemonInHome.Phone;

public sealed class PixelButtonHandler : ButtonHandler
{
    protected override MaterialButton CreatePlatformView() => new PixelButton(Context) { IconGravity = MaterialButton.IconGravityTextStart, IconTintMode = null, SoundEffectsEnabled = false };
}
