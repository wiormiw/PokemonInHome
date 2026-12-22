namespace PokemonInHome.Application.Staff;

/// <summary>Who did what to whom. These lines are the only record of it.</summary>
internal static partial class StaffLog
{
    [LoggerMessage(EventId = 200, Level = LogLevel.Information, Message = "Staff {StaffId} suspended player {PlayerId} until {Until}")]
    public static partial void Suspended(ILogger logger, Guid staffId, Guid playerId, DateTimeOffset until);

    [LoggerMessage(EventId = 201, Level = LogLevel.Information, Message = "Staff {StaffId} ended the suspension of player {PlayerId}")]
    public static partial void SuspensionEnded(ILogger logger, Guid staffId, Guid playerId);

    [LoggerMessage(EventId = 202, Level = LogLevel.Information, Message = "Staff {StaffId} deleted player {PlayerId}")]
    public static partial void PlayerDeleted(ILogger logger, Guid staffId, Guid playerId);

    [LoggerMessage(EventId = 203, Level = LogLevel.Information, Message = "Staff {StaffId} added staff {NewId} as {Role}")]
    public static partial void StaffAdded(ILogger logger, Guid staffId, Guid newId, Domain.Staff.StaffRole role);

    [LoggerMessage(EventId = 204, Level = LogLevel.Information, Message = "Staff {StaffId} removed staff {OldId}")]
    public static partial void StaffRemoved(ILogger logger, Guid staffId, Guid oldId);
}
