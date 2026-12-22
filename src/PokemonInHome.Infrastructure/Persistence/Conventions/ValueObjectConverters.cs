using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using PokemonInHome.Domain.Results;
using PokemonInHome.Domain.TodoLists;
using PokemonInHome.Domain.Users;

namespace PokemonInHome.Infrastructure.Persistence.Conventions;

/// <summary>
/// Conversions for value objects with one value, in the full model. Add one line for each new id or value type.
/// The database holds only values that the domain accepted, so a value that the domain refuses on read is a bug.
/// </summary>
internal static class ValueObjectConverters
{
    public static void Register(ModelConfigurationBuilder builder)
    {
        builder.Properties<TodoListId>().HaveConversion<TodoListIdConverter>();
        builder.Properties<TodoItemId>().HaveConversion<TodoItemIdConverter>();
        builder.Properties<UserId>().HaveConversion<UserIdConverter>().HaveMaxLength(UserId.MaxLength);
        // Postgres keeps timestamptz as UTC, and Npgsql refuses other offsets.
        builder.Properties<DateTimeOffset>().HaveConversion<UtcConverter>();
    }

    internal static Title TitleFrom(string value) => Title.Create(value) switch
    {
        Title title => title,
        Error error => throw new InvalidOperationException($"The database holds a title that is not valid: {error.Code}."),
    };

    private sealed class TodoListIdConverter() : ValueConverter<TodoListId, Guid>(id => id.Value, value => new TodoListId(value));

    private sealed class TodoItemIdConverter() : ValueConverter<TodoItemId, Guid>(id => id.Value, value => new TodoItemId(value));

    private sealed class UserIdConverter() : ValueConverter<UserId, string>(id => id.Value, value => new UserId(value));

    internal sealed class TitleConverter() : ValueConverter<Title, string>(title => title.Value, value => TitleFrom(value));

    private sealed class UtcConverter() : ValueConverter<DateTimeOffset, DateTimeOffset>(value => value.ToUniversalTime(), value => value);
}
