using PokemonInHome.Domain.Staff;

namespace PokemonInHome.Application.Staff;

public sealed record StaffResponse(Guid Id, string Email, StaffRole Role);
