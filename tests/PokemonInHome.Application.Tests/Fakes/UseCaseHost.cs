using Microsoft.Extensions.DependencyInjection;
using PokemonInHome.Application.Abstractions.Identity;
using PokemonInHome.Application.Abstractions.Persistence;
using PokemonInHome.Application.TodoLists;
using PokemonInHome.Domain.TodoLists;

namespace PokemonInHome.Application.Tests.Fakes;

/// <summary>The real use-case pipeline (logging, validation, unit of work) with fakes for its ports.</summary>
internal sealed class UseCaseHost : IDisposable
{
    private readonly ServiceProvider _provider;

    public UseCaseHost()
    {
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddMetrics();
        services.AddSingleton(TimeProvider.System);
        services.AddApplication();
        services.AddSingleton<ITodoListRepository>(Lists);
        services.AddSingleton<IUnitOfWork>(UnitOfWork);
        services.AddSingleton<ICurrentUser>(User);
        services.AddSingleton<ITodoListQueries>(_ => throw new NotSupportedException("The tests here use only commands."));
        _provider = services.BuildServiceProvider(new ServiceProviderOptions { ValidateScopes = true, ValidateOnBuild = true });
    }

    public FakeTodoListRepository Lists { get; } = new();

    public FakeUnitOfWork UnitOfWork { get; } = new();

    public FakeCurrentUser User { get; } = new();

    public T Get<T>() where T : notnull => _provider.CreateScope().ServiceProvider.GetRequiredService<T>();

    public void Dispose() => _provider.Dispose();
}
