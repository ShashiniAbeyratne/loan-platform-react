using System.Reflection;
using NetArchTest.Rules;

namespace RiskScoring.ArchitectureTests;

public class LayerDependencyTests
{
    private static Assembly LoadAssembly(string name) =>
        Assembly.LoadFrom(Path.Combine(AppContext.BaseDirectory, $"{name}.dll"));

    private static readonly Assembly DomainAssembly = LoadAssembly("RiskScoring.Domain");
    private static readonly Assembly ApplicationAssembly = LoadAssembly("RiskScoring.Application");
    private static readonly Assembly InfrastructureAssembly = LoadAssembly("RiskScoring.Infrastructure");

    [Fact]
    public void Domain_Should_Not_Reference_Application() =>
        Assert.True(Types.InAssembly(DomainAssembly)
            .Should().NotHaveDependencyOn("RiskScoring.Application")
            .GetResult().IsSuccessful);

    [Fact]
    public void Domain_Should_Not_Reference_Infrastructure() =>
        Assert.True(Types.InAssembly(DomainAssembly)
            .Should().NotHaveDependencyOn("RiskScoring.Infrastructure")
            .GetResult().IsSuccessful);

    [Fact]
    public void Domain_Should_Not_Reference_API() =>
        Assert.True(Types.InAssembly(DomainAssembly)
            .Should().NotHaveDependencyOn("RiskScoring.API")
            .GetResult().IsSuccessful);

    [Fact]
    public void Application_Should_Not_Reference_Infrastructure() =>
        Assert.True(Types.InAssembly(ApplicationAssembly)
            .Should().NotHaveDependencyOn("RiskScoring.Infrastructure")
            .GetResult().IsSuccessful);

    [Fact]
    public void Application_Should_Not_Reference_API() =>
        Assert.True(Types.InAssembly(ApplicationAssembly)
            .Should().NotHaveDependencyOn("RiskScoring.API")
            .GetResult().IsSuccessful);

    [Fact]
    public void Infrastructure_Should_Not_Reference_API() =>
        Assert.True(Types.InAssembly(InfrastructureAssembly)
            .Should().NotHaveDependencyOn("RiskScoring.API")
            .GetResult().IsSuccessful);
}
