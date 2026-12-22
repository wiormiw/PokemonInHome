using PokemonInHome.Application.Abstractions.Messaging;
using PokemonInHome.Application.Common;
using PokemonInHome.Domain.Staff;

namespace PokemonInHome.Application.Staff.AddStaff;

/// <summary>The new member changes this first password. Never log this record.</summary>
public sealed record AddStaffCommand(string Email, string Password, StaffRole Role) : ICommand<IdResponse>;
