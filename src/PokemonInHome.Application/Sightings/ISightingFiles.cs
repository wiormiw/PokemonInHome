namespace PokemonInHome.Application.Sightings;

/// <summary>The uploaded files that wait for their import.</summary>
public interface ISightingFiles
{
    /// <summary>Sends the content on while it arrives, so a large file uses little memory.</summary>
    Task<IReceivedFile> ReceiveAsync(Stream content, CancellationToken cancellationToken);
}
