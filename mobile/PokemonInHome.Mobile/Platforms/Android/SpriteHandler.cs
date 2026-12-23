using Android.Content.Res;
using Android.Graphics;
using Android.Graphics.Drawables;
using Android.Widget;
using Microsoft.Maui.Handlers;

namespace PokemonInHome.Phone;

/// <summary>An own view, because the picture view of MAUI makes the pixels of a small picture soft.</summary>
internal sealed class SpriteHandler() : ViewHandler<Sprite, ImageView>(Rules)
{
    private static readonly PropertyMapper<Sprite, SpriteHandler> Rules = new(ViewMapper)
    {
        [nameof(Sprite.Name)] = (handler, view) => handler.Show(view),
        [nameof(Sprite.Drawing)] = (handler, view) => handler.Play(view),
        [nameof(Sprite.IsShadow)] = (handler, view) => handler.PlatformView.SetColorFilter(view.IsShadow ? new PorterDuffColorFilter(Android.Graphics.Color.ParseColor("#3b5a4c"), PorterDuff.Mode.SrcIn!) : null),
    };

    protected override ImageView CreatePlatformView()
    {
        var view = new ImageView(Context);
        view.SetScaleType(ImageView.ScaleType.FitCenter);
        return view;
    }

    private async void Show(Sprite view)
    {
        var name = view.Name;
        if (name is null && view.Drawing is not null) return;
        PlatformView.SetImageDrawable(null);
        if (name is null || await MauiContext!.Services.GetRequiredService<SpriteFiles>().ReadAsync(name) is not { } bytes) return;
        var picture = await Task.Run(() => BitmapFactory.DecodeByteArray(bytes, 0, bytes.Length));
        // A row of a list can show another one by now.
        if (picture is null || view.Name != name || view.Handler != this) return;
        PlatformView.SetImageDrawable(Sharp(picture));
    }

    private async void Play(Sprite view)
    {
        if (view.Drawing is not { } bytes) return;
        var strip = await Task.Run(() => BitmapFactory.DecodeByteArray(bytes, 0, bytes.Length));
        if (strip is null || view.Drawing != bytes || view.Handler != this) return;
        var width = strip.Width / view.Frames;
        // Nothing moves when the phone is set to show no animations.
        if (view.Frames == 1 || (OperatingSystem.IsAndroidVersionAtLeast(26) && !Android.Animation.ValueAnimator.AreAnimatorsEnabled()))
        {
            PlatformView.SetImageDrawable(Sharp(Bitmap.CreateBitmap(strip, 0, 0, width, strip.Height)!));
            return;
        }
        var walk = new AnimationDrawable();
        for (var i = 0; i < view.Frames; i++) walk.AddFrame(Sharp(Bitmap.CreateBitmap(strip, i * width, 0, width, strip.Height)!), 1000 / view.Frames);
        PlatformView.SetImageDrawable(walk);
        walk.Start();
    }

    private static BitmapDrawable Sharp(Bitmap picture)
    {
        var sharp = new BitmapDrawable(Resources.System, picture);
        sharp.SetFilterBitmap(false);
        return sharp;
    }
}
