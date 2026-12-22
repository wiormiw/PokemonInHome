using System.Reflection;
using System.Text.RegularExpressions;
using PokemonInHome.Api.Http;
using PokemonInHome.Application.Abstractions.Messaging;
using PokemonInHome.Domain.Abstractions;
using PokemonInHome.Domain.Results;
using PokemonInHome.Domain.TodoLists;

namespace PokemonInHome.Architecture.Tests;

/// <summary>
/// The rules of Clean Architecture with DDD, checked in the compiled IL and in the source files (tip 25.06).
/// The dependencies point inward: Api → Infrastructure → Application → Domain.
/// Application knows only ports. Infrastructure implements them and hides everything else.
/// </summary>
public sealed partial class ArchitectureTests
{
    private static readonly Assembly Domain = typeof(TodoList).Assembly;
    private static readonly Assembly Application = typeof(PokemonInHome.Application.DependencyInjection).Assembly;
    private static readonly Assembly Infrastructure = typeof(PokemonInHome.Infrastructure.DependencyInjection).Assembly;
    private static readonly Assembly Api = typeof(ResultHttp).Assembly;
    private static readonly Assembly[] Source = [Domain, Application, Infrastructure, Api];

    private static void Holds(NetArchTest.Rules.TestResult result, string rule) =>
        result.IsSuccessful.ShouldBeTrue($"{rule}: {string.Join(", ", result.FailingTypeNames ?? [])}");

    private static IEnumerable<string> ReferenceNames(Assembly assembly) =>
        assembly.GetReferencedAssemblies().Select(name => name.Name ?? "");

    // Layers.

    [Fact]
    public void Domain_is_plain_csharp() => Holds(
        Types.InAssembly(Domain).ShouldNot().HaveDependencyOnAny(
            "PokemonInHome.Application", "PokemonInHome.Infrastructure", "PokemonInHome.Api", "Microsoft.EntityFrameworkCore",
            "Microsoft.AspNetCore", "Microsoft.Extensions", "Npgsql", "System.Text.Json", "FluentValidation").GetResult(),
        "Domain uses only the BCL");

    [Fact]
    public void Domain_references_no_assemblies_of_ours_or_any_package() =>
        ReferenceNames(Domain)
            .Where(name => !name.StartsWith("System", StringComparison.Ordinal) && name != "netstandard")
            .ShouldBeEmpty();

    [Fact]
    public void Application_knows_no_persistence_technology_and_no_http()
    {
        Holds(
            Types.InAssembly(Application).ShouldNot().HaveDependencyOnAny(
                "PokemonInHome.Infrastructure", "PokemonInHome.Api", "Npgsql", "Microsoft.AspNetCore").GetResult(),
            "Application talks to the outside only through its ports");
        Holds(
            Types.InAssembly(Application).That().DoNotResideInNamespace("PokemonInHome.Application.Pipeline")
                .ShouldNot().HaveDependencyOn("Microsoft.EntityFrameworkCore").GetResult(),
            "only the pipeline saves, so only the pipeline knows the DbContext");
        ReferenceNames(Application).ShouldNotContain(name =>
            name.StartsWith("Microsoft.EntityFrameworkCore.", StringComparison.Ordinal) || name.StartsWith("Npgsql", StringComparison.Ordinal)
            || name.StartsWith("Microsoft.AspNetCore", StringComparison.Ordinal) || name.StartsWith("PokemonInHome.Infrastructure", StringComparison.Ordinal));
    }

    [Fact]
    public void Infrastructure_does_not_use_the_api() =>
        Holds(Types.InAssembly(Infrastructure).ShouldNot().HaveDependencyOn("PokemonInHome.Api").GetResult(), "Infrastructure does not know the host");

    [Fact]
    public void Infrastructure_shows_only_its_registration() =>
        Types.InAssembly(Infrastructure).That().ArePublic().GetTypes()
            .Where(type => type.Namespace?.EndsWith(".Migrations", StringComparison.Ordinal) != true)
            .Select(type => type.Name)
            .ShouldBe(["DependencyInjection", "OutboxOptions", "PersistenceRegistration"], ignoreOrder: true);

    [Fact]
    public void The_api_reaches_the_use_cases_only_through_handlers() => Holds(
        Types.InAssembly(Api).ShouldNot().HaveDependencyOnAny(
            "Microsoft.EntityFrameworkCore", "PokemonInHome.Domain.TodoLists.ITodoListRepository",
            "PokemonInHome.Application.TodoLists.ITodoListQueries").GetResult(),
        "endpoints call command and query handlers; they never load or save aggregates themselves");

    // The domain model.

    [Fact]
    public void Repositories_exist_only_for_aggregate_roots()
    {
        var repositories = Types.InAssembly(Domain).That().HaveNameEndingWith("Repository").GetTypes().ToList();
        repositories.ShouldNotBeEmpty();
        foreach (var repository in repositories)
        {
            repository.IsInterface.ShouldBeTrue($"{repository.Name} is a port: an interface in Domain, implemented in Infrastructure");
            var aggregateName = repository.Name[1..^"Repository".Length];
            var aggregate = Domain.GetTypes().SingleOrDefault(type => type.Name == aggregateName);
            aggregate.ShouldNotBeNull($"{repository.Name} has no type {aggregateName}");
            typeof(IAggregateRoot).IsAssignableFrom(aggregate).ShouldBeTrue($"{aggregateName} must be an aggregate root to have a repository");
        }
    }

    [Fact]
    public void Domain_state_changes_only_through_methods()
    {
        var publicSetters = Domain.GetTypes()
            .Where(type => type.IsClass)
            .Where(type => !type.IsAssignableTo(typeof(IDomainEvent)) && !type.IsAssignableTo(typeof(Error)))
            .SelectMany(type => type.GetProperties(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly)
                .Where(property => property.SetMethod is { IsPublic: true })
                .Select(property => $"{type.Name}.{property.Name}"));
        publicSetters.ShouldBeEmpty("entities and value objects change only through their methods (tip 25.05)");
    }

    [Fact]
    public void Domain_events_are_sealed_records() => Holds(
        Types.InAssembly(Domain).That().ImplementInterface(typeof(IDomainEvent)).Should().BeSealed().GetResult(),
        "an event is a fact: one type, no subclasses");

    [Fact]
    public void Each_kind_of_error_is_sealed() => Holds(
        Types.InAssembly(Domain).That().Inherit(typeof(Error)).Should().BeSealed().GetResult(),
        "Error is closed: its direct subtypes are the full list, so they must be sealed");

    // Use cases.

    [Theory]
    [InlineData(typeof(ICommandHandler<,>))]
    [InlineData(typeof(IQueryHandler<,>))]
    public void Handlers_are_internal_sealed_and_named_after_their_use_case(Type handlerInterface)
    {
        var handlers = Types.InAssembly(Application).That().ImplementInterface(handlerInterface)
            .And().DoNotResideInNamespace("PokemonInHome.Application.Pipeline");
        handlers.GetTypes().ShouldNotBeEmpty();

        Holds(handlers.Should().BeSealed().And().NotBePublic().And().HaveNameEndingWith("Handler").GetResult(),
            "handlers are details of their slice");
    }

    [Fact]
    public void Command_handlers_never_save_the_pipeline_does() => Holds(
        Types.InAssembly(Application).That().ImplementInterface(typeof(ICommandHandler<,>))
            .And().DoNotResideInNamespace("PokemonInHome.Application.Pipeline")
            .ShouldNot().HaveDependencyOn("Microsoft.EntityFrameworkCore").GetResult(),
        "a handler that saves by itself can save after a refusal");

    [Fact]
    public void The_DbContext_is_the_unit_of_work_without_a_wrapper() =>
        Source.SelectMany(assembly => assembly.GetTypes()).Select(type => type.Name)
            .ShouldNotContain(name => name.Contains("UnitOfWork", StringComparison.Ordinal));

    // Code style.

    [Fact]
    public void Logging_goes_through_source_generated_LoggerMessage_methods_only() => Holds(
        Types.InAssemblies(Source).ShouldNot().HaveDependencyOn("Microsoft.Extensions.Logging.LoggerExtensions").GetResult(),
        "no logger.LogInformation(...) calls; declare a [LoggerMessage] partial method instead");

    [Theory]
    [InlineData("MediatR")]
    [InlineData("AutoMapper")]
    [InlineData("Scrutor")]
    public void Banned_libraries_are_not_referenced(string library)
    {
        foreach (var assembly in Source) ReferenceNames(assembly).ShouldNotContain(library);
    }

    [Fact]
    public void Each_source_file_holds_one_top_level_type()
    {
        var crowded = SourceFiles().Where(path => TopLevelType().Count(File.ReadAllText(path)) > 1)
            .Select(path => Path.GetRelativePath(SourceFolder(), path));
        crowded.ShouldBeEmpty("move each extra type to a file with its own name");
    }

    private static IEnumerable<string> SourceFiles()
    {
        var separator = Path.DirectorySeparatorChar;
        return Directory.EnumerateFiles(SourceFolder(), "*.cs", SearchOption.AllDirectories)
            .Where(path => !path.Contains($"{separator}obj{separator}", StringComparison.Ordinal)
                && !path.Contains($"{separator}bin{separator}", StringComparison.Ordinal)
                && !path.Contains($"{separator}Migrations{separator}", StringComparison.Ordinal));
    }

    /// <summary>A type declaration at column 0. File-scoped namespaces put top-level types there. <c>file</c> types do not count.</summary>
    [GeneratedRegex(@"^(?:public |internal )?(?:sealed |static |abstract |partial |readonly |closed )*(?:class|record|struct|interface|enum|union) ", RegexOptions.Multiline)]
    private static partial Regex TopLevelType();

    /// <summary>The <c>src</c> folder, found from the folder of the test assembly.</summary>
    private static string SourceFolder()
    {
        for (var folder = new DirectoryInfo(AppContext.BaseDirectory); folder is not null; folder = folder.Parent)
        {
            if (File.Exists(Path.Combine(folder.FullName, "PokemonInHome.slnx"))) return Path.Combine(folder.FullName, "src");
        }
        throw new InvalidOperationException("PokemonInHome.slnx not found above " + AppContext.BaseDirectory);
    }
}
