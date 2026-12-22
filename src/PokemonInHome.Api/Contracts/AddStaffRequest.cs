using PokemonInHome.Domain.Staff;

namespace PokemonInHome.Api.Contracts;

public sealed record AddStaffRequest
{
    public required string Email { get; init; }

    public required string Password { get; init; }

    public required StaffRole Role { get; init; }
}
