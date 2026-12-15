using System.Reflection;
using Agenda.Application.Abstractions.Messaging;
using Agenda.Domain.Abstractions;
using Agenda.Infrastructure.Persistence;
using NetArchTest.Rules;

namespace Agenda.UnitTests.Architecture;

public class LayerDependencyTests
{
    private const string ApplicationNamespace = "Agenda.Application";
    private const string InfrastructureNamespace = "Agenda.Infrastructure";
    private const string ApiNamespace = "Agenda.Api";

    private static readonly Assembly DomainAssembly = typeof(Entity).Assembly;
    private static readonly Assembly ApplicationAssembly = typeof(ICommand).Assembly;
    private static readonly Assembly InfrastructureAssembly = typeof(DatabaseInitializer).Assembly;

    [Fact]
    public void Domain_ShouldNotDependOnOuterLayersOrFrameworks()
    {
        var result = Types.InAssembly(DomainAssembly)
            .ShouldNot()
            .HaveDependencyOnAny(
                ApplicationNamespace,
                InfrastructureNamespace,
                ApiNamespace,
                "Microsoft.EntityFrameworkCore",
                "MediatR",
                "FluentValidation")
            .GetResult();

        result.IsSuccessful.Should().BeTrue(Describe(result));
    }

    [Fact]
    public void Application_ShouldNotDependOnInfrastructureOrPersistenceDetails()
    {
        var result = Types.InAssembly(ApplicationAssembly)
            .ShouldNot()
            .HaveDependencyOnAny(InfrastructureNamespace, ApiNamespace, "Microsoft.EntityFrameworkCore", "Dapper", "Npgsql")
            .GetResult();

        result.IsSuccessful.Should().BeTrue(Describe(result));
    }

    [Fact]
    public void Infrastructure_ShouldNotDependOnTheApi()
    {
        var result = Types.InAssembly(InfrastructureAssembly)
            .ShouldNot()
            .HaveDependencyOn(ApiNamespace)
            .GetResult();

        result.IsSuccessful.Should().BeTrue(Describe(result));
    }

    [Fact]
    public void Handlers_ShouldBeSealedAndInternal()
    {
        var result = Types.InAssembly(ApplicationAssembly)
            .That()
            .HaveNameEndingWith("Handler")
            .Should()
            .BeSealed()
            .And()
            .NotBePublic()
            .GetResult();

        result.IsSuccessful.Should().BeTrue(Describe(result));
    }

    private static string Describe(TestResult result) =>
        $"offending types: {string.Join(", ", result.FailingTypeNames ?? [])}";
}
