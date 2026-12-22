using FluentValidation;

namespace PokemonInHome.Application.Staff.AddStaff;

internal sealed class AddStaffCommandValidator : AbstractValidator<AddStaffCommand>
{
    // Hashing time grows with the length, so a very long password is a cheap attack.
    public AddStaffCommandValidator()
    {
        RuleFor(command => command.Email).EmailAddress().MaximumLength(254).Must(email => !email.Contains('\0'));
        RuleFor(command => command.Password).MaximumLength(128);
    }
}
