using FluentValidation;

namespace PokemonInHome.Application.Staff.SuspendPlayer;

internal sealed class SuspendPlayerCommandValidator : AbstractValidator<SuspendPlayerCommand>
{
    public const int MaxReason = 200;

    public SuspendPlayerCommandValidator()
    {
        RuleFor(command => command.Days).InclusiveBetween(1, 3650);
        RuleFor(command => command.Reason).NotEmpty().MaximumLength(MaxReason).Must(reason => !reason.Contains('\0'));
    }
}
