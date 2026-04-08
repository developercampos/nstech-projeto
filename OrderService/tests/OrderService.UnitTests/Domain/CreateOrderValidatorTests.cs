using OrderService.Application.DTOs;
using OrderService.Application.Validators;

namespace OrderService.UnitTests.Domain;

public class CreateOrderValidatorTests
{
    private readonly CreateOrderRequestValidator _validator = new();

    [Fact]
    public void Validate_WithValidRequest_ShouldPass()
    {
        var request = new CreateOrderRequest("João", new List<OrderItemRequest>
        {
            new(Guid.NewGuid(), 2)
        });

        var result = _validator.Validate(request);
        Assert.True(result.IsValid);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public void Validate_WithEmptyCustomerName_ShouldFail(string? name)
    {
        var request = new CreateOrderRequest(name!, new List<OrderItemRequest>
        {
            new(Guid.NewGuid(), 1)
        });

        var result = _validator.Validate(request);
        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == "CustomerName");
    }

    [Fact]
    public void Validate_WithNoItems_ShouldFail()
    {
        var request = new CreateOrderRequest("João", new List<OrderItemRequest>());

        var result = _validator.Validate(request);
        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == "Items");
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(-100)]
    public void Validate_WithInvalidQuantity_ShouldFail(int quantity)
    {
        var request = new CreateOrderRequest("João", new List<OrderItemRequest>
        {
            new(Guid.NewGuid(), quantity)
        });

        var result = _validator.Validate(request);
        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName.Contains("Quantity"));
    }

    [Fact]
    public void Validate_WithQuantityOver1000_ShouldFail()
    {
        var request = new CreateOrderRequest("João", new List<OrderItemRequest>
        {
            new(Guid.NewGuid(), 1001)
        });

        var result = _validator.Validate(request);
        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName.Contains("Quantity"));
    }

    [Fact]
    public void Validate_WithEmptyProductId_ShouldFail()
    {
        var request = new CreateOrderRequest("João", new List<OrderItemRequest>
        {
            new(Guid.Empty, 1)
        });

        var result = _validator.Validate(request);
        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName.Contains("ProductId"));
    }
}
