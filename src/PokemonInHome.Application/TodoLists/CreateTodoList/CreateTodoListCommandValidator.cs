using FluentValidation;

namespace PokemonInHome.Application.TodoLists.CreateTodoList;

internal sealed class CreateTodoListCommandValidator : AbstractValidator<CreateTodoListCommand>
{
    public CreateTodoListCommandValidator() => RuleFor(command => command.Title).ValidTitle();
}
