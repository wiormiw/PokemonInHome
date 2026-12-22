using System.Net;
using System.Security.Cryptography;
using Amazon.S3;
using Amazon.S3.Model;
using Amazon.S3.Transfer;
using Microsoft.Extensions.Options;
using PokemonInHome.Application.Sightings;
using PokemonInHome.Infrastructure.Storage;

namespace PokemonInHome.Infrastructure.Sightings;

/// <summary>The uploads that wait for their import, in object storage, so every instance of the app can read them.</summary>
internal sealed class SightingFiles(IAmazonS3 s3, IOptions<S3Options> options) : ISightingFiles
{
    private const string Folder = "sightings/";

    /// <summary>The memory that one upload uses.</summary>
    private const int PartSize = 8 << 20;

    private readonly string _bucket = options.Value.Bucket;

    public async Task<IReceivedFile> ReceiveAsync(Stream content, CancellationToken cancellationToken)
    {
        var key = Guid.CreateVersion7();
        using var sha256 = SHA256.Create();
        // The bytes go through the hash on their way to the storage. It sends them in parts, and removes the parts after a failure.
        await using var hashing = new CryptoStream(content, sha256, CryptoStreamMode.Read, leaveOpen: true);
        using var transfer = new TransferUtility(s3);
        await transfer.UploadAsync(
            new TransferUtilityUploadRequest { BucketName = _bucket, Key = NameOf(key), InputStream = hashing, PartSize = PartSize, AutoCloseStream = false, ContentType = "text/csv" },
            cancellationToken);
        var size = (await s3.GetObjectMetadataAsync(_bucket, NameOf(key), cancellationToken)).ContentLength;
        return new ReceivedFile(this, key, size, Convert.ToHexStringLower(sha256.Hash!));
    }

    /// <summary>The file from this byte to its end, or null when it is lost.</summary>
    public async Task<Stream?> OpenAsync(Guid key, long from, CancellationToken cancellationToken)
    {
        try
        {
            var response = await s3.GetObjectAsync(
                new GetObjectRequest { BucketName = _bucket, Key = NameOf(key), ByteRange = new ByteRange($"bytes={from}-") }, cancellationToken);
            return response.ResponseStream;
        }
        catch (AmazonS3Exception exception) when (exception.StatusCode == HttpStatusCode.RequestedRangeNotSatisfiable)
        {
            // All bytes are read already, and only the end of the import is missing.
            return Stream.Null;
        }
        catch (AmazonS3Exception exception) when (exception.StatusCode == HttpStatusCode.NotFound && exception.ErrorCode != "NoSuchBucket")
        {
            return null;
        }
    }

    public Task DeleteAsync(Guid key, CancellationToken cancellationToken) => s3.DeleteObjectAsync(_bucket, NameOf(key), cancellationToken);

    /// <summary>Removes files that no import needs: the server stopped in the middle of an upload, or before the save.</summary>
    public async Task DeleteForgottenAsync(IReadOnlySet<Guid> needed, DateTime before, CancellationToken cancellationToken)
    {
        using var transfer = new TransferUtility(s3);
        await transfer.AbortMultipartUploadsAsync(_bucket, before, cancellationToken);

        var names = needed.Select(NameOf).ToHashSet();
        await foreach (var file in s3.Paginators.ListObjectsV2(new ListObjectsV2Request { BucketName = _bucket, Prefix = Folder }).S3Objects.WithCancellation(cancellationToken))
        {
            if (file.LastModified < before && !names.Contains(file.Key)) await s3.DeleteObjectAsync(_bucket, file.Key, cancellationToken);
        }
    }

    private static string NameOf(Guid key) => $"{Folder}{key}.csv";

    private sealed class ReceivedFile(SightingFiles files, Guid key, long size, string hash) : IReceivedFile
    {
        private bool _isKept;

        public Guid Key => key;

        public long Size => size;

        public string Hash => hash;

        public void Keep() => _isKept = true;

        public async ValueTask DisposeAsync()
        {
            if (!_isKept) await files.DeleteAsync(key, CancellationToken.None);
        }
    }
}
