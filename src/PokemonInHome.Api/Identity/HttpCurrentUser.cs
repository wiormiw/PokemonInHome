using System.Security.Claims;
using PokemonInHome.Application.Abstractions.Identity;
using PokemonInHome.Domain.Players;

namespace PokemonInHome.Api.Identity;

/// <summary>The player of the request, from the validated cookie or token. Identity writes the account id to the "sub" claim.</summary>
internal sealed class HttpCurrentUser(IHttpContextAccessor accessor) : ICurrentUser
{
    public const string SubjectClaim = "sub";

    public PlayerId Id =>
        accessor.HttpContext?.User is { Identity.IsAuthenticated: true } user && user.FindFirstValue(SubjectClaim) is { } subject
            ? new PlayerId(Guid.Parse(subject))
            : throw new InvalidOperationException("The request has no authenticated user with a 'sub' claim.");
}
