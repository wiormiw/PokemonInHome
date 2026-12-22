using System.Reflection;
using System.Text.RegularExpressions;
using PokemonInHome.Api.Http;
using Microsoft.Extensions.DependencyInjection;
using PokemonInHome.Application.Abstractions.Messaging;
using PokemonInHome.Application.Events;
using PokemonInHome.Domain.Abstractions;
using PokemonInHome.Domain.Results;
using PokemonInHome.Domain.Players;

namespace PokemonInHome.Architecture.Tests;

/// <summary>
/// The rules of Clean Architecture with DDD, checked in the compiled IL and in the source files (tip 25.06).
/// The dependencies point inward: Api → Infrastructure → Application → Domain.
/// Application uses the DbContext directly and has ports for the rest. Infrastructure implements them and hides everything else.
/// </summary>
public sealed partial class ArchitectureTests
{
    private static readonly Assembly Domain = typeof(Player).Assembly;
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
    public void Application_uses_EF_Core_but_no_database_provider_and_no_http()
    {
        Holds(
            Types.InAssembly(Application).ShouldNot().HaveDependencyOnAny(
                "PokemonInHome.Infrastructure", "PokemonInHome.Api", "Npgsql", "Microsoft.AspNetCore").GetResult(),
            "the DbContext is the port to the database; everything else has its own port");
        ReferenceNames(Application).ShouldNotContain(name =>
            name.StartsWith("Npgsql", StringComparison.Ordinal) || name.StartsWith("Microsoft.AspNetCore", StringComparison.Ordinal)
            || name.StartsWith("PokemonInHome.Infrastructure", StringComparison.Ordinal));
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
        Types.InAssembly(Api).ShouldNot().HaveDependencyOn("Microsoft.EntityFrameworkCore").GetResult(),
        "endpoints call command and query handlers; they never load or save aggregates themselves");

    // The domain model.

    [Fact]
    public void Domain_state_changes_only_through_methods()
    {
        var publicSetters = Domain.GetTypes()
            .Where(type => type.IsClass)
            .Where(type => !type.IsAssignableTo(typeof(IDomainEvent)) && !type.IsAssignableTo(typeof(Error)))
            .SelectMany(type => type.GetProperties(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly)
                // An init accessor runs only while the object is made, so it is not a change.
                .Where(property => property.SetMethod is { IsPublic: true } set
                    && !set.ReturnParameter.GetRequiredCustomModifiers().Contains(typeof(System.Runtime.CompilerServices.IsExternalInit)))
                .Select(property => $"{type.Name}.{property.Name}"));
        publicSetters.ShouldBeEmpty("entities and value objects change only through their methods (tip 25.05)");
    }

    [Fact]
    public void Domain_events_are_sealed_records() => Holds(
        Types.InAssembly(Domain).That().AreClasses().And().ImplementInterface(typeof(IDomainEvent)).Should().BeSealed().GetResult(),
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
    public void Only_the_pipeline_saves()
    {
        var application = Path.Combine(SourceFolder(), "PokemonInHome.Application");
        SourceFiles()
            .Where(path => path.StartsWith(application, StringComparison.Ordinal) && !path.StartsWith(Path.Combine(application, "Pipeline"), StringComparison.Ordinal))
            .Where(path => Saves().IsMatch(File.ReadAllText(path)))
            .Select(path => Path.GetRelativePath(application, path))
            .ShouldBeEmpty("a handler that saves by itself can save after a refusal, and bulk updates skip the domain events");
    }

    /// <summary>EF Core has both already: DbContext is the unit of work, and DbSet is the repository.</summary>
    [Fact]
    public void The_DbContext_has_no_wrapper() =>
        Source.SelectMany(assembly => assembly.GetTypes()).Select(type => type.Name)
            .ShouldNotContain(name => name.Contains("UnitOfWork", StringComparison.Ordinal) || name.EndsWith("Repository", StringComparison.Ordinal)
                || name.EndsWith("Queries", StringComparison.Ordinal));

    // Domain events.

    [Fact]
    public void Outbox_handlers_do_not_use_the_DbContext() => Holds(
        Types.InAssembly(Application).That().ImplementInterface(typeof(IOutboxHandler<>)).ShouldNot().HaveDependencyOn("Microsoft.EntityFrameworkCore").GetResult(),
        "outbox handlers run after the commit and can run two times; only in-transaction handlers change aggregates");

    [Fact]
    public void Every_outbox_event_is_registered()
    {
        var services = new ServiceCollection();
        PokemonInHome.Application.DependencyInjection.AddApplication(services);
        using var provider = services.BuildServiceProvider();
        var registry = provider.GetRequiredService<DomainEventRegistry>();

        Domain.GetTypes().Where(type => type.IsClass && type.IsAssignableTo(typeof(IOutboxEvent)))
            .Where(type => registry.Find(DomainEventRegistry.Name(type)) != type)
            .ShouldBeEmpty("the outbox cannot read an event that no feature registers, and it becomes a dead letter");
    }

    // Code style.

    [Fact]
    public void Logging_goes_through_source_generated_LoggerMessage_methods_only() => Holds(
        Types.InAssemblies(Source).ShouldNot().HaveDependencyOn("Microsoft.Extensions.Logging.LoggerExtensions").GetResult(),
        "no logger.LogInformation(...) calls; declare a [LoggerMessage] partial method instead");

    [Theory]
    [InlineData("MediatR")]
    [InlineData("AutoMapper")]
    [InlineData("Scrutor")]
    [InlineData("MassTransit")]
    [InlineData("FluentAssertions")]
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

    [GeneratedRegex(@"\.(?:SaveChanges|ExecuteUpdate|ExecuteDelete|BeginTransaction)(?:Async)?\(")]
    private static partial Regex Saves();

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
