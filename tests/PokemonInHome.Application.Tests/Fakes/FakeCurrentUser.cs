using PokemonInHome.Application.Abstractions.Identity;
using PokemonInHome.Domain.Users;

namespace PokemonInHome.Application.Tests.Fakes;

internal sealed class FakeCurrentUser : ICurrentUser
{
    public UserId Id { get; set; } = new("alice");
}
