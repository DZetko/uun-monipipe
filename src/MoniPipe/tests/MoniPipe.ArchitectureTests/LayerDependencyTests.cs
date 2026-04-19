using FluentAssertions;
using NetArchTest.Rules;

namespace MoniPipe.ArchitectureTests;

public class LayerDependencyTests
{
    private const string DomainNamespace = "MoniPipe.Domain";
    private const string ApplicationNamespace = "MoniPipe.Application";
    private const string InfrastructureNamespace = "MoniPipe.Infrastructure";
    private const string ApiNamespace = "MoniPipe.Api";

    [Fact]
    public void Domain_ShouldNotDependOn_AnyOtherLayer()
    {
        var result = Types.InAssembly(typeof(Domain.Common.Result).Assembly)
            .Should()
            .NotHaveDependencyOnAny(ApplicationNamespace, InfrastructureNamespace, ApiNamespace)
            .GetResult();

        result.IsSuccessful.Should().BeTrue(
            because: "domain must not depend on outer layers. Offenders: {0}",
            string.Join(", ", result.FailingTypeNames ?? Array.Empty<string>()));
    }

    [Fact]
    public void Application_ShouldNotDependOn_InfrastructureOrApi()
    {
        var assembly = AppDomain.CurrentDomain.GetAssemblies()
            .FirstOrDefault(a => a.GetName().Name == ApplicationNamespace)
            ?? System.Reflection.Assembly.Load(ApplicationNamespace);

        var result = Types.InAssembly(assembly)
            .Should()
            .NotHaveDependencyOnAny(InfrastructureNamespace, ApiNamespace)
            .GetResult();

        result.IsSuccessful.Should().BeTrue(
            because: "application must not depend on infrastructure or api. Offenders: {0}",
            string.Join(", ", result.FailingTypeNames ?? Array.Empty<string>()));
    }

    [Fact]
    public void Infrastructure_ShouldNotDependOn_Api()
    {
        var assembly = AppDomain.CurrentDomain.GetAssemblies()
            .FirstOrDefault(a => a.GetName().Name == InfrastructureNamespace)
            ?? System.Reflection.Assembly.Load(InfrastructureNamespace);

        var result = Types.InAssembly(assembly)
            .Should()
            .NotHaveDependencyOn(ApiNamespace)
            .GetResult();

        result.IsSuccessful.Should().BeTrue(
            because: "infrastructure must not depend on api. Offenders: {0}",
            string.Join(", ", result.FailingTypeNames ?? Array.Empty<string>()));
    }
}
