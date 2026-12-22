namespace PokemonInHome.Application.Sightings.GetImport;

/// <summary>
/// Running, Completed, or Failed: then send the same file again to continue. The percent is of the bytes.
/// Rejected lines are not a sighting, and were skipped.
/// </summary>
public sealed record ImportResponse(Guid Id, string State, int Percent, long Rows, long Rejected);
