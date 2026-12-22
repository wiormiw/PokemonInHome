using PokemonInHome.Domain.Results;

namespace PokemonInHome.Application.Abstractions.Messaging;

public interface IQueryHandler<in TQuery, TResult> where TQuery : IQuery<TResult> where TResult : notnull
{
    Task<Result<TResult>> Handle(TQuery query, CancellationToken cancellationToken);
}
