using FluentValidation;

namespace PokemonInHome.Application.Accounts.ResetPassword;

internal sealed class ResetPasswordCommandValidator : AbstractValidator<ResetPasswordCommand>
{
    // Hashing time grows with the length, so a very long password is a cheap attack.
    public ResetPasswordCommandValidator() => RuleFor(command => command.Password).MaximumLength(128);
}
