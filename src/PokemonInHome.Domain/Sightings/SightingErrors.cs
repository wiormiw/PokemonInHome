using PokemonInHome.Domain.Results;

namespace PokemonInHome.Domain.Sightings;

/// <summary>All refusals about sightings, in one place. The codes are public API: do not change them.</summary>
public static class SightingErrors
{
    public static NotFoundError NotFound(SightingImportId id) => new("import.not_found", $"You have no import {id}.");

    public static ConflictError AlreadyImported => new("import.already_imported", "This file is imported already, or it is running.");
}
