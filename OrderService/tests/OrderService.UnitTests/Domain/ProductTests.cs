using OrderService.Domain.Entities;
using OrderService.Domain.Exceptions;
using OrderService.Domain.ValueObjects;

namespace OrderService.UnitTests.Domain;

public class ProductTests
{
    [Fact]
    public void Create_WithValidData_ShouldSucceed()
    {
        var product = new Product("Notebook", new Money(1000m), 10);

        Assert.Equal("Notebook", product.Name);
        Assert.Equal(1000m, product.UnitPrice.Amount);
        Assert.Equal(10, product.AvailableQuantity);
    }

    [Fact]
    public void Create_WithEmptyName_ShouldThrowDomainException()
    {
        Assert.Throws<DomainException>(() => new Product("", new Money(100m), 5));
    }

    [Fact]
    public void Create_WithNegativeStock_ShouldThrowDomainException()
    {
        Assert.Throws<DomainException>(() => new Product("Produto", new Money(100m), -1));
    }

    [Fact]
    public void ReserveStock_WithSufficientQuantity_ShouldDecrease()
    {
        var product = new Product("Mouse", new Money(50m), 10);

        product.ReserveStock(4);

        Assert.Equal(6, product.AvailableQuantity);
    }

    [Fact]
    public void ReserveStock_ExceedingAvailable_ShouldThrowDomainException()
    {
        var product = new Product("Mouse", new Money(50m), 3);

        Assert.Throws<DomainException>(() => product.ReserveStock(5));
    }

    [Fact]
    public void ReserveStock_WithZeroQuantity_ShouldThrowDomainException()
    {
        var product = new Product("Mouse", new Money(50m), 10);

        Assert.Throws<DomainException>(() => product.ReserveStock(0));
    }

    [Fact]
    public void RestoreStock_ShouldIncreaseAvailableQuantity()
    {
        var product = new Product("Teclado", new Money(200m), 5);
        product.ReserveStock(3);

        product.RestoreStock(3);

        Assert.Equal(5, product.AvailableQuantity);
    }
}
