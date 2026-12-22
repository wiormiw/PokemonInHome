namespace PokemonInHome.Phone;

/// <summary>Pictures from the server, kept on the phone. Android empties this folder when it needs the space.</summary>
internal sealed class SpriteFiles(HttpClient http, ApiClient api) : IDisposable
{
    /// <summary>A box shows many at once.</summary>
    private readonly SemaphoreSlim _few = new(6);

    public void Dispose() => _few.Dispose();

    public async Task<byte[]?> ReadAsync(string name)
    {
        var path = Path.Combine(FileSystem.CacheDirectory, "sprites", name);
        await _few.WaitAsync();
        try
        {
            if (File.Exists(path)) return await File.ReadAllBytesAsync(path);
            if (await api.SessionAsync() is not { } session) return null;
            var bytes = await http.GetByteArrayAsync($"{session.Server}/api/sprites/{name}");
            Directory.CreateDirectory(Path.GetDirectoryName(path)!);
            // First next to it: a half file would stay broken.
            var half = $"{path}.{Guid.NewGuid():N}";
            await File.WriteAllBytesAsync(half, bytes);
            File.Move(half, path, overwrite: true);
            return bytes;
        }
        catch (Exception error) when (error is HttpRequestException or OperationCanceledException or IOException)
        {
            // The name of the Pokémon stands beside it, so the app goes on without the picture.
            return null;
        }
        finally
        {
            _few.Release();
        }
    }
}
