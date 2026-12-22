using PokemonInHome.Domain.Abstractions;
using PokemonInHome.Domain.Results;
using PokemonInHome.Domain.Species;

namespace PokemonInHome.Domain.Players;

/// <summary>A person who plays. There is one player for each account, with the same id.</summary>
public sealed class Player : AggregateRoot<PlayerId>
{
    private Player() { }

    public TrainerName Name { get; private init; } = null!;

    /// <summary>For the unique index and the lookup by name.</summary>
    public string NormalizedName { get; private init; } = null!;

    public TrainerId TrainerId { get; private init; }

    public Region Hometown { get; private init; }

    /// <summary>Where the player is now.</summary>
    public Region Region { get; private set; }

    /// <summary>In the order of the first visit.</summary>
    public IReadOnlyList<Region> OpenRegions { get; private set; } = [];

    /// <summary>Null: the trainer did not choose yet.</summary>
    public TrainerLook? Look { get; private set; }

    public static Player Register(PlayerId id, TrainerName name, Region hometown) => new()
    {
        Id = id,
        Name = name,
        NormalizedName = name.Normalized,
        TrainerId = TrainerId.New(),
        Hometown = hometown,
        Region = hometown,
        OpenRegions = [hometown],
    };

    public void Wear(TrainerLook look) => Look = look;

    /// <summary>An open region is always free. A new one needs a passport: see <see cref="RegionRules.IsDone"/>.</summary>
    public Result<Success> TravelTo(Region region, bool hasPassport)
    {
        if (!OpenRegions.Contains(region))
        {
            if (!hasPassport) return PlayerErrors.PassportNeeded;
            OpenRegions = [.. OpenRegions, region];
            Raise(new RegionOpened(Id.Value, region));
        }
        Region = region;
        return Success.Value;
    }
}
