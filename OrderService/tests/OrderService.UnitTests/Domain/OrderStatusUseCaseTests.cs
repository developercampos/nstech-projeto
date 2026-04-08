using Microsoft.Extensions.Logging;
using Moq;
using OrderService.Application.Interfaces;
using OrderService.Application.UseCases.Commands;
using OrderService.Domain.Entities;
using OrderService.Domain.ValueObjects;

namespace OrderService.UnitTests.Domain;

public class ConfirmOrderUseCaseTests
{
    private readonly Mock<IOrderRepository> _repo = new();
    private readonly Mock<ILogger<ConfirmOrderUseCase>> _logger = new();

    private ConfirmOrderUseCase CreateSut() => new(_repo.Object, _logger.Object);

    private static Order CreateOrderWithItem()
    {
        var order = Order.Create("Cliente Teste");
        var product = new Product("Produto", new Money(100m), 10);
        order.AddItem(product, 1);
        return order;
    }

    [Fact]
    public async Task Execute_WithCreatedOrder_ShouldReturnConfirmed()
    {
        var order = CreateOrderWithItem();
        _repo.Setup(r => r.GetByIdWithItemsAsync(order.Id, default)).ReturnsAsync(order);
        _repo.Setup(r => r.SaveChangesAsync(default)).Returns(Task.CompletedTask);

        var result = await CreateSut().ExecuteAsync(order.Id);

        Assert.True(result.IsSuccess);
        Assert.Equal("Confirmed", result.Value!.Status);
    }

    [Fact]
    public async Task Execute_WithNonexistentOrder_ShouldReturnFailure()
    {
        _repo.Setup(r => r.GetByIdWithItemsAsync(It.IsAny<Guid>(), default))
             .ReturnsAsync((Order?)null);

        var result = await CreateSut().ExecuteAsync(Guid.NewGuid());

        Assert.False(result.IsSuccess);
        Assert.Contains("not found", result.Error, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task Execute_WhenAlreadyConfirmed_ShouldBeIdempotentAndSucceed()
    {
        var order = CreateOrderWithItem();
        order.Confirm();

        _repo.Setup(r => r.GetByIdWithItemsAsync(order.Id, default)).ReturnsAsync(order);
        _repo.Setup(r => r.SaveChangesAsync(default)).Returns(Task.CompletedTask);

        var result = await CreateSut().ExecuteAsync(order.Id);

        Assert.True(result.IsSuccess);
        Assert.Equal("Confirmed", result.Value!.Status);
    }

    [Fact]
    public async Task Execute_WhenCanceled_ShouldReturnFailure()
    {
        var order = CreateOrderWithItem();
        order.Cancel();

        _repo.Setup(r => r.GetByIdWithItemsAsync(order.Id, default)).ReturnsAsync(order);

        var result = await CreateSut().ExecuteAsync(order.Id);

        Assert.False(result.IsSuccess);
        Assert.Contains("cancel", result.Error, StringComparison.OrdinalIgnoreCase);
    }
}

public class CancelOrderUseCaseTests
{
    private readonly Mock<IOrderRepository> _repo = new();
    private readonly Mock<ILogger<CancelOrderUseCase>> _logger = new();

    private CancelOrderUseCase CreateSut() => new(_repo.Object, _logger.Object);

    private static Order CreateOrderWithItem()
    {
        var order = Order.Create("Cliente Cancel");
        var product = new Product("Produto", new Money(50m), 10);
        order.AddItem(product, 2);
        return order;
    }

    [Fact]
    public async Task Execute_WithCreatedOrder_ShouldReturnCanceled()
    {
        var order = CreateOrderWithItem();
        _repo.Setup(r => r.GetByIdWithItemsAsync(order.Id, default)).ReturnsAsync(order);
        _repo.Setup(r => r.SaveChangesAsync(default)).Returns(Task.CompletedTask);

        var result = await CreateSut().ExecuteAsync(order.Id);

        Assert.True(result.IsSuccess);
        Assert.Equal("Canceled", result.Value!.Status);
    }

    [Fact]
    public async Task Execute_WithNonexistentOrder_ShouldReturnFailure()
    {
        _repo.Setup(r => r.GetByIdWithItemsAsync(It.IsAny<Guid>(), default))
             .ReturnsAsync((Order?)null);

        var result = await CreateSut().ExecuteAsync(Guid.NewGuid());

        Assert.False(result.IsSuccess);
        Assert.Contains("not found", result.Error, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task Execute_WhenAlreadyCanceled_ShouldBeIdempotentAndSucceed()
    {
        var order = CreateOrderWithItem();
        order.Cancel();

        _repo.Setup(r => r.GetByIdWithItemsAsync(order.Id, default)).ReturnsAsync(order);
        _repo.Setup(r => r.SaveChangesAsync(default)).Returns(Task.CompletedTask);

        var result = await CreateSut().ExecuteAsync(order.Id);

        Assert.True(result.IsSuccess);
        Assert.Equal("Canceled", result.Value!.Status);
    }

    [Fact]
    public async Task Execute_WhenConfirmed_ShouldReturnFailure()
    {
        var order = CreateOrderWithItem();
        order.Confirm();

        _repo.Setup(r => r.GetByIdWithItemsAsync(order.Id, default)).ReturnsAsync(order);

        var result = await CreateSut().ExecuteAsync(order.Id);

        Assert.False(result.IsSuccess);
        Assert.Contains("confirm", result.Error, StringComparison.OrdinalIgnoreCase);
    }
}
