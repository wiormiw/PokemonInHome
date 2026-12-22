using PokemonInHome.Domain.Staff;

namespace PokemonInHome.Application.Abstractions.Identity;

/// <summary>The member of the staff of the current request. Only for endpoints that ask for a permission.</summary>
public interface ICurrentStaff
{
    Guid Id { get; }

    StaffRole Role { get; }
}
