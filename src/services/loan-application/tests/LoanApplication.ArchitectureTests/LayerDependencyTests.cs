using System.Reflection;
using NetArchTest.Rules;

namespace LoanApplication.ArchitectureTests;

public class LayerDependencyTests
{
    private static Assembly LoadAssembly(string name) =>
        Assembly.LoadFrom(Path.Combine(AppContext.BaseDirectory, $"{name}.dll"));

    private static readonly Assembly DomainAssembly = LoadAssembly("LoanApplication.Domain");
    private static readonly Assembly ApplicationAssembly = LoadAssembly("LoanApplication.Application");
    private static readonly Assembly InfrastructureAssembly = LoadAssembly("LoanApplication.Infrastructure");

    [Fact]
    public void Domain_Should_Not_Reference_Application() =>
        Assert.True(Types.InAssembly(DomainAssembly)
            .Should().NotHaveDependencyOn("LoanApplication.Application")
            .GetResult().IsSuccessful);

    [Fact]
    public void Domain_Should_Not_Reference_Infrastructure() =>
        Assert.True(Types.InAssembly(DomainAssembly)
            .Should().NotHaveDependencyOn("LoanApplication.Infrastructure")
            .GetResult().IsSuccessful);

    [Fact]
    public void Domain_Should_Not_Reference_API() =>
        Assert.True(Types.InAssembly(DomainAssembly)
            .Should().NotHaveDependencyOn("LoanApplication.API")
            .GetResult().IsSuccessful);

    [Fact]
    public void Application_Should_Not_Reference_Infrastructure() =>
        Assert.True(Types.InAssembly(ApplicationAssembly)
            .Should().NotHaveDependencyOn("LoanApplication.Infrastructure")
            .GetResult().IsSuccessful);

    [Fact]
    public void Application_Should_Not_Reference_API() =>
        Assert.True(Types.InAssembly(ApplicationAssembly)
            .Should().NotHaveDependencyOn("LoanApplication.API")
            .GetResult().IsSuccessful);

    [Fact]
    public void Infrastructure_Should_Not_Reference_API() =>
        Assert.True(Types.InAssembly(InfrastructureAssembly)
            .Should().NotHaveDependencyOn("LoanApplication.API")
            .GetResult().IsSuccessful);
}
