using System.Net;
using Amazon.S3;
using Amazon.S3.Model;
using Microsoft.Extensions.Options;
using PokemonInHome.Application.Sprites;

namespace PokemonInHome.Infrastructure.Storage;

/// <summary>
/// The pictures in our object storage. It fills itself: the first time that somebody needs a picture, it comes from the PokeAPI repository.
/// Two requests at that moment both fetch it, and both save the same bytes.
/// </summary>
internal sealed class SpriteFiles(IAmazonS3 s3, HttpClient source, IOptions<S3Options> options) : ISpriteFiles
{
    /// <summary>They belong to Nintendo. Pictures of our own under the same names in the storage replace them.</summary>
    public static readonly Uri Source = new("https://raw.githubusercontent.com/PokeAPI/sprites/master/sprites/pokemon/versions/generation-v/black-white/");

    private readonly string _bucket = options.Value.Bucket;

    public async Task<byte[]?> ReadAsync(string name, CancellationToken cancellationToken)
    {
        var key = $"sprites/{name}";
        try
        {
            using var saved = await s3.GetObjectAsync(_bucket, key, cancellationToken);
            using var bytes = new MemoryStream();
            await saved.ResponseStream.CopyToAsync(bytes, cancellationToken);
            return bytes.ToArray();
        }
        catch (AmazonS3Exception exception) when (exception.StatusCode == HttpStatusCode.NotFound && exception.ErrorCode != "NoSuchBucket")
        {
            // Nobody needed it before.
        }

        using var answer = await source.GetAsync(name, cancellationToken);
        if (answer.StatusCode == HttpStatusCode.NotFound) return null;
        answer.EnsureSuccessStatusCode();
        var picture = await answer.Content.ReadAsByteArrayAsync(cancellationToken);
        using var content = new MemoryStream(picture);
        await s3.PutObjectAsync(
            new PutObjectRequest { BucketName = _bucket, Key = key, InputStream = content, ContentType = name.EndsWith(".gif", StringComparison.Ordinal) ? "image/gif" : "image/png" },
            cancellationToken);
        return picture;
    }
}
