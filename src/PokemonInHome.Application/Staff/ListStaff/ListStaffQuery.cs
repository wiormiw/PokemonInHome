using PokemonInHome.Application.Abstractions.Messaging;

namespace PokemonInHome.Application.Staff.ListStaff;

public sealed record ListStaffQuery : IQuery<StaffResponse[]>;
