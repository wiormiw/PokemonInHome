using System.Buffers;
using System.Security.Cryptography;
using Microsoft.Extensions.Options;
using PokemonInHome.Application.Sightings;

namespace PokemonInHome.Infrastructure.Sightings;

/// <summary>Uploads in a folder. A file has the name of its hash, and the ending ".part" until it is complete.</summary>
internal sealed class SightingFiles(IOptions<SightingOptions> options) : ISightingFiles
{
    private const int BufferSize = 81920;

    public string PathOf(string hash) => Path.Combine(options.Value.Folder, hash + ".csv");

    public async Task<IReceivedFile> ReceiveAsync(Stream content, CancellationToken cancellationToken)
    {
        Directory.CreateDirectory(options.Value.Folder);
        var part = Path.Combine(options.Value.Folder, $"{Guid.NewGuid():N}.part");
        var buffer = ArrayPool<byte>.Shared.Rent(BufferSize);
        try
        {
            using var hash = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
            long size = 0;
            await using (var file = new FileStream(part, FileMode.CreateNew, FileAccess.Write, FileShare.None, bufferSize: 0, useAsync: true))
            {
                int read;
                while ((read = await content.ReadAsync(buffer, cancellationToken)) > 0)
                {
                    hash.AppendData(buffer, 0, read);
                    await file.WriteAsync(buffer.AsMemory(0, read), cancellationToken);
                    size += read;
                }
            }
            var name = Convert.ToHexStringLower(hash.GetHashAndReset());
            return new ReceivedFile(part, PathOf(name), size, name);
        }
        catch
        {
            File.Delete(part);
            throw;
        }
        finally
        {
            ArrayPool<byte>.Shared.Return(buffer);
        }
    }

    public IEnumerable<string> OlderThan(DateTime time) => !Directory.Exists(options.Value.Folder)
        ? []
        : Directory.EnumerateFiles(options.Value.Folder).Where(path => File.GetLastWriteTimeUtc(path) < time);

    private sealed class ReceivedFile(string part, string final, long size, string hash) : IReceivedFile
    {
        public long Size => size;

        public string Hash => hash;

        public void Keep() => File.Move(part, final, overwrite: true);

        public void Dispose() => File.Delete(part);
    }
}
