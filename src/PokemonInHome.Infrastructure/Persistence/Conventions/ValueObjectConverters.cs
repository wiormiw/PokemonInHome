using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using PokemonInHome.Domain.Battles;
using PokemonInHome.Domain.Chats;
using PokemonInHome.Domain.Encounters;
using PokemonInHome.Domain.Feed;
using PokemonInHome.Domain.Players;
using PokemonInHome.Domain.Pokedex;
using PokemonInHome.Domain.Pokemon;
using PokemonInHome.Domain.Results;
using PokemonInHome.Domain.Sightings;
using PokemonInHome.Domain.Species;
using PokemonInHome.Domain.Trades;

namespace PokemonInHome.Infrastructure.Persistence.Conventions;

/// <summary>
/// Conversions for value objects with one value, in the full model. Add one line for each new id or value type.
/// The database holds only values that the domain accepted, so a value that the domain refuses on read is a bug.
/// </summary>
internal static class ValueObjectConverters
{
    public static void Register(ModelConfigurationBuilder builder)
    {
        builder.Properties<PlayerId>().HaveConversion<PlayerIdConverter>();
        builder.Properties<TrainerId>().HaveConversion<TrainerIdConverter>();
        builder.Properties<FriendshipId>().HaveConversion<FriendshipIdConverter>();
        builder.Properties<ChatMessageId>().HaveConversion<ChatMessageIdConverter>();
        builder.Properties<ChatGroupId>().HaveConversion<ChatGroupIdConverter>();
        builder.Properties<FeedPostId>().HaveConversion<FeedPostIdConverter>();
        builder.Properties<EncounterId>().HaveConversion<EncounterIdConverter>();
        builder.Properties<OwnedPokemonId>().HaveConversion<OwnedPokemonIdConverter>();
        builder.Properties<Nickname>().HaveConversion<NicknameConverter>().HaveMaxLength(Nickname.MaxLength);
        builder.Properties<TradeOfferId>().HaveConversion<TradeOfferIdConverter>();
        builder.Properties<PokedexEntryId>().HaveConversion<PokedexEntryIdConverter>();
        builder.Properties<BattleId>().HaveConversion<BattleIdConverter>();
        builder.Properties<SightingImportId>().HaveConversion<SightingImportIdConverter>();
        builder.Properties<SpeciesId>().HaveConversion<SpeciesIdConverter>();
        builder.Properties<TrainerName>().HaveConversion<TrainerNameConverter>().HaveMaxLength(TrainerName.MaxLength);
        // Postgres keeps timestamptz as UTC, and Npgsql refuses other offsets.
        builder.Properties<DateTimeOffset>().HaveConversion<UtcConverter>();
    }

    private static TrainerName TrainerNameFrom(string value) => TrainerName.Create(value) switch
    {
        TrainerName name => name,
        Error error => throw new InvalidOperationException($"The database holds a trainer name that is not valid: {error.Code}."),
    };

    private static Nickname NicknameFrom(string value) => Nickname.Create(value) switch
    {
        Nickname nickname => nickname,
        Error error => throw new InvalidOperationException($"The database holds a nickname that is not valid: {error.Code}."),
    };

    private sealed class OwnedPokemonIdConverter() : ValueConverter<OwnedPokemonId, Guid>(id => id.Value, value => new OwnedPokemonId(value));

    private sealed class TradeOfferIdConverter() : ValueConverter<TradeOfferId, Guid>(id => id.Value, value => new TradeOfferId(value));

    private sealed class NicknameConverter() : ValueConverter<Nickname, string>(nickname => nickname.Value, value => NicknameFrom(value));

    /// <summary>Not private: a list of players needs it by name.</summary>
    internal sealed class PlayerIdConverter() : ValueConverter<PlayerId, Guid>(id => id.Value, value => new PlayerId(value));

    private sealed class TrainerIdConverter() : ValueConverter<TrainerId, int>(id => id.Value, value => new TrainerId(value));

    private sealed class FriendshipIdConverter() : ValueConverter<FriendshipId, Guid>(id => id.Value, value => new FriendshipId(value));

    private sealed class ChatMessageIdConverter() : ValueConverter<ChatMessageId, Guid>(id => id.Value, value => new ChatMessageId(value));

    private sealed class ChatGroupIdConverter() : ValueConverter<ChatGroupId, Guid>(id => id.Value, value => new ChatGroupId(value));

    private sealed class FeedPostIdConverter() : ValueConverter<FeedPostId, Guid>(id => id.Value, value => new FeedPostId(value));

    private sealed class EncounterIdConverter() : ValueConverter<EncounterId, Guid>(id => id.Value, value => new EncounterId(value));

    private sealed class PokedexEntryIdConverter() : ValueConverter<PokedexEntryId, Guid>(id => id.Value, value => new PokedexEntryId(value));

    private sealed class BattleIdConverter() : ValueConverter<BattleId, Guid>(id => id.Value, value => new BattleId(value));

    private sealed class SightingImportIdConverter() : ValueConverter<SightingImportId, Guid>(id => id.Value, value => new SightingImportId(value));

    private sealed class SpeciesIdConverter() : ValueConverter<SpeciesId, int>(id => id.Value, value => new SpeciesId(value));

    private sealed class TrainerNameConverter() : ValueConverter<TrainerName, string>(name => name.Value, value => TrainerNameFrom(value));

    private sealed class UtcConverter() : ValueConverter<DateTimeOffset, DateTimeOffset>(value => value.ToUniversalTime(), value => value);
}
