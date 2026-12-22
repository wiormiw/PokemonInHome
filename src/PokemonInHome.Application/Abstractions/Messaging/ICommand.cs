namespace PokemonInHome.Application.Abstractions.Messaging;

/// <summary>A request that changes one aggregate. The pipeline saves it when the handler succeeds.</summary>
public interface ICommand<TResult> where TResult : notnull;
