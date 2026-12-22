using System.Security.Claims;
using PokemonInHome.Application.Abstractions.Messaging;

namespace PokemonInHome.Application.Accounts.ChangePassword;

/// <summary>A new password for a player who knows the old one. Never log this record.</summary>
public sealed record ChangePasswordCommand(string Current, string Password) : ICommand<ClaimsPrincipal>;
