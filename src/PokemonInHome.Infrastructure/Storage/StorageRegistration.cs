using Amazon.Runtime;
using Amazon.S3;
using Microsoft.Extensions.Options;
using PokemonInHome.Application.Sprites;

namespace PokemonInHome.Infrastructure.Storage;

internal static class StorageRegistration
{
    public static IHostApplicationBuilder AddStorage(this IHostApplicationBuilder builder)
    {
        builder.Services.AddOptions<S3Options>().BindConfiguration(S3Options.Section).ValidateDataAnnotations().ValidateOnStart();
        builder.Services.AddSingleton<IAmazonS3>(provider =>
        {
            var options = provider.GetRequiredService<IOptions<S3Options>>().Value;
            return string.IsNullOrEmpty(options.Endpoint)
                ? new AmazonS3Client()
                // The bucket in the path: a server of our own has no DNS name for each bucket.
                : new AmazonS3Client(new BasicAWSCredentials(options.AccessKey, options.SecretKey), new AmazonS3Config { ServiceURL = options.Endpoint, ForcePathStyle = true });
        });
        builder.Services.AddHttpClient<ISpriteFiles, SpriteFiles>(source => source.BaseAddress = SpriteFiles.Source);
        builder.Services.AddHostedService<SpriteDownloader>();
        return builder;
    }

    public static async Task CreateBucketAsync(this IServiceProvider services)
    {
        var options = services.GetRequiredService<IOptions<S3Options>>().Value;
        if (!options.CreateBucket) return;
        try
        {
            await services.GetRequiredService<IAmazonS3>().PutBucketAsync(options.Bucket);
        }
        catch (AmazonS3Exception exception) when (exception.ErrorCode is "BucketAlreadyOwnedByYou" or "BucketAlreadyExists")
        {
            // An earlier start made it.
        }
    }
}
