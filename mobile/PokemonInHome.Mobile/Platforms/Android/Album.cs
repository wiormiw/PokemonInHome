using Android.Content;
using Android.Provider;

namespace PokemonInHome.Phone;

internal static class Album
{
    /// <summary>Into the photos of the phone. Before Android 10 that needs a permission, so there the player shares the picture instead.</summary>
    public static async Task SaveAsync(byte[] picture, string name)
    {
        if (!OperatingSystem.IsAndroidVersionAtLeast(29))
        {
            await ShareAsync(picture, name);
            return;
        }
        var photos = Android.App.Application.Context.ContentResolver!;
        var about = new ContentValues();
        about.Put(MediaStore.IMediaColumns.DisplayName, $"{name}.png");
        about.Put(MediaStore.IMediaColumns.MimeType, "image/png");
        about.Put(MediaStore.IMediaColumns.RelativePath, "Pictures/Pokemon in Home");
        var place = photos.Insert(MediaStore.Images.Media.ExternalContentUri!, about) ?? throw new IOException("No room for the picture");
        await using var file = photos.OpenOutputStream(place) ?? throw new IOException("No room for the picture");
        await file.WriteAsync(picture);
        Says.Short("It is in your photos now");
    }

    public static async Task ShareAsync(byte[] picture, string name)
    {
        var path = Path.Combine(FileSystem.CacheDirectory, $"{name}.png");
        await File.WriteAllBytesAsync(path, picture);
        await Share.Default.RequestAsync(new ShareFileRequest(name, new ShareFile(path, "image/png")));
    }
}
