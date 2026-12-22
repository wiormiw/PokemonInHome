using FluentValidation;

namespace PokemonInHome.Application.TodoLists.RenameTodoList;

internal sealed class RenameTodoListCommandValidator : AbstractValidator<RenameTodoListCommand>
{
    public RenameTodoListCommandValidator() => RuleFor(command => command.Title).ValidTitle();
}
