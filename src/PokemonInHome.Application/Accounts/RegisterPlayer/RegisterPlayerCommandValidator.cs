using FluentValidation;

namespace PokemonInHome.Application.Accounts.RegisterPlayer;

/// <summary>The password rules are in Identity, and the name rules are in the TrainerName value object.</summary>
internal sealed class RegisterPlayerCommandValidator : AbstractValidator<RegisterPlayerCommand>
{
    public RegisterPlayerCommandValidator()
    {
        RuleFor(command => command.Email).EmailAddress().Must(email => !email.Any(char.IsControl)).WithMessage("Give a valid email address.").MaximumLength(256);
        // Hashing time grows with the length, so a very long password is a cheap attack.
        RuleFor(command => command.Password).MaximumLength(128);
    }
}
