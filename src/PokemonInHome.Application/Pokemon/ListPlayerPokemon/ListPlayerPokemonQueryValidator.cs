using FluentValidation;
using PokemonInHome.Application.Common.Paging;

namespace PokemonInHome.Application.Pokemon.ListPlayerPokemon;

internal sealed class ListPlayerPokemonQueryValidator : AbstractValidator<ListPlayerPokemonQuery>
{
    public ListPlayerPokemonQueryValidator()
    {
        RuleFor(query => query.Page).ValidPage();
        RuleFor(query => query.PageSize).ValidPageSize();
        RuleFor(query => query.Search).MaximumLength(Collection.LongestSearch);
    }
}
