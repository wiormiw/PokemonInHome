namespace PokemonInHome.Domain.Sightings;

public enum ImportState
{
    Running,
    Completed,

    /// <summary>The file is lost. An upload of the same file continues it.</summary>
    Failed,
}
