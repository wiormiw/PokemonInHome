using System.ComponentModel.DataAnnotations;

namespace PokemonInHome.Infrastructure.Storage;

/// <summary>Object storage with the S3 protocol: RustFS in the containers of this repository, or any other server that speaks it. Bound from "S3".</summary>
internal sealed class S3Options
{
    public const string Section = "S3";

    /// <summary>The address of the server. Empty: Amazon S3 itself, with the credentials and the region of the environment.</summary>
    public string? Endpoint { get; init; }

    public string? AccessKey { get; init; }

    public string? SecretKey { get; init; }

    [Required]
    public string Bucket { get; init; } = "pokemon-in-home";

    /// <summary>Makes the bucket at startup. In production the credentials should not be able to do that.</summary>
    public bool CreateBucket { get; init; }

    /// <summary>Fetches all missing pictures of the Pokémon after the start, so the game does not need the internet for them later.</summary>
    public bool DownloadSprites { get; init; }
}
