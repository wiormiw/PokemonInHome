using FluentValidation;

namespace PokemonInHome.Application.Accounts.ChangePassword;

internal sealed class ChangePasswordCommandValidator : AbstractValidator<ChangePasswordCommand>
{
    // Hashing time grows with the length, so a very long password is a cheap attack.
    public ChangePasswordCommandValidator()
    {
        RuleFor(command => command.Current).MaximumLength(128);
        RuleFor(command => command.Password).MaximumLength(128);
    }
}
