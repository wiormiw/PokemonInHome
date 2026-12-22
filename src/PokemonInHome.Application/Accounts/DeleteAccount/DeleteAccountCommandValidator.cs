using FluentValidation;

namespace PokemonInHome.Application.Accounts.DeleteAccount;

internal sealed class DeleteAccountCommandValidator : AbstractValidator<DeleteAccountCommand>
{
    // Hashing time grows with the length, so a very long password is a cheap attack.
    public DeleteAccountCommandValidator() => RuleFor(command => command.Password).MaximumLength(128);
}
