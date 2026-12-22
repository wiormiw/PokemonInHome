using FluentValidation;

namespace PokemonInHome.Application.Common.Paging;

/// <summary>The limits of a paged query.</summary>
internal static class PagingRules
{
    /// <summary>A larger page number overflows the offset.</summary>
    public static IRuleBuilderOptions<T, int> ValidPage<T>(this IRuleBuilder<T, int> rule) => rule.InclusiveBetween(1, 100_000);

    public static IRuleBuilderOptions<T, int> ValidPageSize<T>(this IRuleBuilder<T, int> rule) => rule.InclusiveBetween(1, 100);
}
