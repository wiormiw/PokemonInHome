using Android.Content;
using Android.Graphics.Drawables;
using Android.Runtime;
using Microsoft.Maui.Platform;

namespace PokemonInHome.Phone;

/// <summary>Keeps its frame: MAUI puts its own background back later, without asking the mappers in Frames.</summary>
public sealed class PixelButton : MauiMaterialButton
{
    public PixelButton(Context context) : base(context)
    {
    }

    /// <summary>Android sets the first background before the other constructor is done.</summary>
    private PixelButton(IntPtr handle, JniHandleOwnership owner) : base(handle, owner)
    {
    }

#pragma warning disable CS0618, CS0672 // Old, but the one that all other ways go through.
    public override void SetBackgroundDrawable(Drawable? background)
    {
        if (background is PixelDrawable || Background is not PixelDrawable) base.SetBackgroundDrawable(background);
    }
#pragma warning restore CS0618, CS0672
}
