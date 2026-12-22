using PokemonInHome.Domain.Abstractions;
using PokemonInHome.Domain.Players;
using PokemonInHome.Domain.Results;

namespace PokemonInHome.Domain.Sightings;

/// <summary>
/// The progress of one uploaded file. It moves in the same transaction as the rows of a batch,
/// so after a crash the import continues at <see cref="Position"/>, and no row is lost or counted two times.
/// </summary>
public sealed class SightingImport : AggregateRoot<SightingImportId>
{
    /// <summary>A SHA-256 in hex.</summary>
    public const int HashLength = 64;

    private SightingImport() { }

    public PlayerId UploaderId { get; private init; }

    /// <summary>The content of the file. The same content counts one time.</summary>
    public string Hash { get; private init; } = null!;

    /// <summary>The name of the file in the storage.</summary>
    public Guid FileKey { get; private set; }

    public ImportState State { get; private set; }

    /// <summary>Bytes.</summary>
    public long Size { get; private init; }

    /// <summary>The byte after the last line that is saved.</summary>
    public long Position { get; private set; }

    public long Rows { get; private set; }

    /// <summary>Lines that are not a sighting. They are skipped.</summary>
    public long Rejected { get; private set; }

    public static SightingImport Start(PlayerId uploader, long size, string hash, Guid fileKey) =>
        new() { Id = SightingImportId.New(), UploaderId = uploader, Size = size, Hash = hash, FileKey = fileKey, State = ImportState.Running };

    public void Advance(long position, int rows, int rejected)
    {
        if (State != ImportState.Running || position < Position)
            throw new DomainException("import.wrong_batch", $"Import {Id} is {State} at {Position}, so it cannot take a batch that ends at {position}.");
        Position = position;
        Rows += rows;
        Rejected += rejected;
    }

    public void Complete()
    {
        State = ImportState.Completed;
        Raise(new SightingsImported(Id.Value, UploaderId.Value));
    }

    public void LoseFile() => State = ImportState.Failed;

    /// <summary>The same content is here again, so the position is still right.</summary>
    public Result<Success> Continue(Guid fileKey)
    {
        if (State != ImportState.Failed) return SightingErrors.AlreadyImported;
        State = ImportState.Running;
        FileKey = fileKey;
        return Success.Value;
    }
}
