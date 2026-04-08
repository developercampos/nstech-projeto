using NetArchTest.Rules;

namespace OrderService.ArchTests;

/// <summary>
/// Testes de arquitetura — garantem que as regras da Clean Architecture
/// são respeitadas em tempo de build/CI. Se alguém colocar uma regra no
/// lugar errado, esses testes quebram e avisam antes do code review.
/// </summary>
public class ArchitectureTests
{
    private const string DomainNs      = "OrderService.Domain";
    private const string ApplicationNs = "OrderService.Application";
    private const string InfrastructureNs = "OrderService.Infrastructure";
    private const string ApiNs         = "OrderService.API";

    // ─── Domain não depende de nada externo ───────────────────────────────

    [Fact]
    public void Domain_ShouldNotDependOn_Application()
    {
        var result = Types.InAssembly(typeof(Domain.Entities.Order).Assembly)
            .ShouldNot()
            .HaveDependencyOn(ApplicationNs)
            .GetResult();

        Assert.True(result.IsSuccessful,
            $"Domain não deve depender de Application. Violações: {string.Join(", ", result.FailingTypeNames ?? [])}");
    }

    [Fact]
    public void Domain_ShouldNotDependOn_Infrastructure()
    {
        var result = Types.InAssembly(typeof(Domain.Entities.Order).Assembly)
            .ShouldNot()
            .HaveDependencyOn(InfrastructureNs)
            .GetResult();

        Assert.True(result.IsSuccessful,
            $"Domain não deve depender de Infrastructure. Violações: {string.Join(", ", result.FailingTypeNames ?? [])}");
    }

    [Fact]
    public void Domain_ShouldNotDependOn_API()
    {
        var result = Types.InAssembly(typeof(Domain.Entities.Order).Assembly)
            .ShouldNot()
            .HaveDependencyOn(ApiNs)
            .GetResult();

        Assert.True(result.IsSuccessful,
            $"Domain não deve depender de API. Violações: {string.Join(", ", result.FailingTypeNames ?? [])}");
    }

    // ─── Application não depende de Infrastructure nem de API ─────────────

    [Fact]
    public void Application_ShouldNotDependOn_Infrastructure()
    {
        var result = Types.InAssembly(typeof(Application.UseCases.Commands.CreateOrderUseCase).Assembly)
            .ShouldNot()
            .HaveDependencyOn(InfrastructureNs)
            .GetResult();

        Assert.True(result.IsSuccessful,
            $"Application não deve depender de Infrastructure. Violações: {string.Join(", ", result.FailingTypeNames ?? [])}");
    }

    [Fact]
    public void Application_ShouldNotDependOn_API()
    {
        var result = Types.InAssembly(typeof(Application.UseCases.Commands.CreateOrderUseCase).Assembly)
            .ShouldNot()
            .HaveDependencyOn(ApiNs)
            .GetResult();

        Assert.True(result.IsSuccessful,
            $"Application não deve depender de API. Violações: {string.Join(", ", result.FailingTypeNames ?? [])}");
    }

    // ─── Regras de naming para Use Cases ──────────────────────────────────

    [Fact]
    public void UseCases_ShouldBeNamedWithUseCaseSuffix()
    {
        var result = Types.InAssembly(typeof(Application.UseCases.Commands.CreateOrderUseCase).Assembly)
            .That()
            .ResideInNamespace($"{ApplicationNs}.UseCases")
            .And()
            .AreClasses()
            .Should()
            .HaveNameEndingWith("UseCase")
            .GetResult();

        Assert.True(result.IsSuccessful,
            $"Use cases devem terminar com 'UseCase'. Violações: {string.Join(", ", result.FailingTypeNames ?? [])}");
    }

    // ─── Domain entities devem ser sealed ou ter construtor privado ────────

    [Fact]
    public void DomainExceptions_ShouldInheritFromDomainException()
    {
        var result = Types.InAssembly(typeof(Domain.Entities.Order).Assembly)
            .That()
            .ResideInNamespace($"{DomainNs}.Exceptions")
            .And()
            .AreClasses()
            .Should()
            .Inherit(typeof(Domain.Exceptions.DomainException))
            .Or()
            .BeOfType(typeof(Domain.Exceptions.DomainException))
            .GetResult();

        Assert.True(result.IsSuccessful,
            $"Exceções de domínio devem herdar de DomainException. Violações: {string.Join(", ", result.FailingTypeNames ?? [])}");
    }
}
