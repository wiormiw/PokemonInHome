namespace PokemonInHome.Application.Abstractions.Messaging;

/// <summary>A request that only reads. The pipeline never saves after it.</summary>
public interface IQuery<TResult> where TResult : notnull;
