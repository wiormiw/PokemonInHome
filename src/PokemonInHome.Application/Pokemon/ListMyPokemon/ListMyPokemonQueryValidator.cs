using FluentValidation;
using PokemonInHome.Application.Common.Paging;

namespace PokemonInHome.Application.Pokemon.ListMyPokemon;

internal sealed class ListMyPokemonQueryValidator : AbstractValidator<ListMyPokemonQuery>
{
    public ListMyPokemonQueryValidator()
    {
        RuleFor(query => query.Page).ValidPage();
        RuleFor(query => query.PageSize).ValidPageSize();
        RuleFor(query => query.Search).MaximumLength(Collection.LongestSearch);
    }
}
