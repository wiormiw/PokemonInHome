using Microsoft.AspNetCore.SignalR;
using PokemonInHome.Api.Identity;

namespace PokemonInHome.Api.Realtime;

/// <summary>SignalR looks for a different claim by default, and then a message to a user silently reaches nobody.</summary>
internal sealed class PlayerIdProvider : IUserIdProvider
{
    public string? GetUserId(HubConnectionContext connection) => connection.User.FindFirst(HttpCurrentUser.SubjectClaim)?.Value;
}
