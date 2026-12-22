using FluentValidation;

namespace PokemonInHome.Application.TodoLists.AddTodoItem;

internal sealed class AddTodoItemCommandValidator : AbstractValidator<AddTodoItemCommand>
{
    public AddTodoItemCommandValidator() => RuleFor(command => command.Title).ValidTitle();
}
