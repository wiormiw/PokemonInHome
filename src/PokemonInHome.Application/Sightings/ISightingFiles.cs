namespace PokemonInHome.Application.Sightings;

/// <summary>The uploaded files that wait for their import.</summary>
public interface ISightingFiles
{
    /// <summary>Writes the content to disk while it arrives, so a large file does not use memory.</summary>
    Task<IReceivedFile> ReceiveAsync(Stream content, CancellationToken cancellationToken);
}
