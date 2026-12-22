using FluentValidation;
using PokemonInHome.Application.Common.Paging;

namespace PokemonInHome.Application.Feed.GetFeed;

internal sealed class GetFeedQueryValidator : AbstractValidator<GetFeedQuery>
{
    public GetFeedQueryValidator()
    {
        RuleFor(query => query.Page).ValidPage();
        RuleFor(query => query.PageSize).ValidPageSize();
    }
}
