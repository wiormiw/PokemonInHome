using PokemonInHome.Application.Abstractions.Messaging;
using PokemonInHome.Domain.Results;

namespace PokemonInHome.Application.Staff.RemoveStaff;

public sealed record RemoveStaffCommand(Guid Id) : ICommand<Success>;
