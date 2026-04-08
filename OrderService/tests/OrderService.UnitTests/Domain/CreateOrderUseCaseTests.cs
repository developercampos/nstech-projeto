using Microsoft.Extensions.Logging;
using Moq;
using OrderService.Application.DTOs;
using OrderService.Application.Interfaces;
using OrderService.Application.UseCases.Commands;
using OrderService.Domain.Entities;
using OrderService.Domain.ValueObjects;

namespace OrderService.UnitTests.Domain;

public class CreateOrderUseCaseTests
{
    private readonly Mock<IOrderRepository> _orderRepo = new();
    private readonly Mock<IProductRepository> _productRepo = new();
    private readonly Mock<ILogger<CreateOrderUseCase>> _logger = new();

    private CreateOrderUseCase CreateSut() =>
        new(_orderRepo.Object, _productRepo.Object, _logger.Object);

    private static Product MakeProduct(string name = "Notebook", decimal price = 500m, int stock = 10)
        => new(name, new Money(price), stock);

    [Fact]
    public async Task Execute_WithValidRequest_ShouldReturnSuccess()
    {
        var product = MakeProduct();
        var productId = product.Id;

        _productRepo
            .Setup(r => r.GetByIdsAsync(It.IsAny<IEnumerable<Guid>>(), default))
            .ReturnsAsync(new List<Product> { product });

        _orderRepo.Setup(r => r.AddAsync(It.IsAny<Order>(), default)).Returns(Task.CompletedTask);
        _orderRepo.Setup(r => r.SaveChangesAsync(default)).Returns(Task.CompletedTask);

        var request = new CreateOrderRequest("Maria", new List<OrderItemRequest>
        {
            new(productId, 2)
        });

        var result = await CreateSut().ExecuteAsync(request);

        Assert.True(result.IsSuccess);
        Assert.Equal("Maria", result.Value!.CustomerName);
        Assert.Equal("Created", result.Value.Status);
        Assert.Equal(1000m, result.Value.Total);
    }

    [Fact]
    public async Task Execute_WithNoItems_ShouldReturnFailure()
    {
        var request = new CreateOrderRequest("Ana", new List<OrderItemRequest>());

        var result = await CreateSut().ExecuteAsync(request);

        Assert.False(result.IsSuccess);
        Assert.Contains("at least one item", result.Error, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task Execute_WithMissingProduct_ShouldReturnFailure()
    {
        _productRepo
            .Setup(r => r.GetByIdsAsync(It.IsAny<IEnumerable<Guid>>(), default))
            .ReturnsAsync(new List<Product>()); // produto não encontrado

        var request = new CreateOrderRequest("Pedro", new List<OrderItemRequest>
        {
            new(Guid.NewGuid(), 1)
        });

        var result = await CreateSut().ExecuteAsync(request);

        Assert.False(result.IsSuccess);
        Assert.Contains("not found", result.Error, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task Execute_WithInsufficientStock_ShouldReturnFailure()
    {
        var product = MakeProduct(stock: 2); // só 2 em estoque

        _productRepo
            .Setup(r => r.GetByIdsAsync(It.IsAny<IEnumerable<Guid>>(), default))
            .ReturnsAsync(new List<Product> { product });

        var request = new CreateOrderRequest("Carlos", new List<OrderItemRequest>
        {
            new(product.Id, 10) // pedindo 10
        });

        var result = await CreateSut().ExecuteAsync(request);

        Assert.False(result.IsSuccess);
        Assert.Contains("stock", result.Error, StringComparison.OrdinalIgnoreCase);
    }
}
