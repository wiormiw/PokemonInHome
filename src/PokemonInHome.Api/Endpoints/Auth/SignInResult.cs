using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity;
using PokemonInHome.Api.Http;
using PokemonInHome.Domain.Results;

namespace PokemonInHome.Api.Endpoints.Auth;

internal static class SignInResult
{
    /// <summary>Writes the session cookie (web), or the tokens in the body (mobile), or the refusal.</summary>
    public static Results<SignInHttpResult, ProblemHttpResult> ToSignIn(this Result<ClaimsPrincipal> result, bool bearer) => result switch
    {
        // Persistent: the cookie also survives closing the browser.
        ClaimsPrincipal principal => TypedResults.SignIn(principal, new AuthenticationProperties { IsPersistent = true },
            bearer ? IdentityConstants.BearerScheme : IdentityConstants.ApplicationScheme),
        Error error => error.ToProblem(),
    };
}
