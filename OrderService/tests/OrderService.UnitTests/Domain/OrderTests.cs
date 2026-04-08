using OrderService.Domain.Entities;
using OrderService.Domain.Enums;
using OrderService.Domain.Exceptions;
using OrderService.Domain.ValueObjects;

namespace OrderService.UnitTests.Domain;

public class OrderTests
{
    // ─── Helpers ──────────────────────────────────────────────────────────────

    private static Product CreateProduct(string name = "Notebook", decimal price = 100m, int stock = 10) =>
        new(name, new Money(price), stock);

    // ─── Criação ──────────────────────────────────────────────────────────────

    [Fact]
    public void Create_WithValidCustomer_ShouldHaveCreatedStatus()
    {
        var order = Order.Create("Maria Silva");

        Assert.Equal(OrderStatus.Created, order.Status);
        Assert.Equal("Maria Silva", order.CustomerName);
        Assert.Empty(order.Items);
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData(null)]
    public void Create_WithEmptyCustomerName_ShouldThrowDomainException(string? name)
    {
        Assert.Throws<DomainException>(() => Order.Create(name!));
    }

    // ─── Itens ───────────────────────────────────────────────────────────────

    [Fact]
    public void AddItem_WithValidProduct_ShouldAddItemAndDecreaseStock()
    {
        var order = Order.Create("João");
        var product = CreateProduct(stock: 10);

        order.AddItem(product, 3);

        Assert.Single(order.Items);
        Assert.Equal(3, order.Items.First().Quantity);
        Assert.Equal(7, product.AvailableQuantity);
    }

    [Fact]
    public void AddItem_WithZeroQuantity_ShouldThrowDomainException()
    {
        var order = Order.Create("João");
        var product = CreateProduct();

        Assert.Throws<DomainException>(() => order.AddItem(product, 0));
    }

    [Fact]
    public void AddItem_ExceedingStock_ShouldThrowDomainException()
    {
        var order = Order.Create("João");
        var product = CreateProduct(stock: 5);

        Assert.Throws<DomainException>(() => order.AddItem(product, 6));
    }

    [Fact]
    public void AddItem_ToConfirmedOrder_ShouldThrowDomainException()
    {
        var order = Order.Create("João");
        var product = CreateProduct();
        order.AddItem(product, 1);
        order.Confirm();

        var otherProduct = CreateProduct("Mouse");
        Assert.Throws<DomainException>(() => order.AddItem(otherProduct, 1));
    }

    [Fact]
    public void Total_ShouldSumAllItemPrices()
    {
        var order = Order.Create("Ana");
        order.AddItem(CreateProduct("Produto A", price: 100m, stock: 10), 2); // 200
        order.AddItem(CreateProduct("Produto B", price: 50m, stock: 10), 3);  // 150

        Assert.Equal(350m, order.Total.Amount);
    }

    // ─── Confirm ─────────────────────────────────────────────────────────────

    [Fact]
    public void Confirm_WithItems_ShouldChangeStatusToConfirmed()
    {
        var order = Order.Create("Carlos");
        order.AddItem(CreateProduct(), 1);

        order.Confirm();

        Assert.Equal(OrderStatus.Confirmed, order.Status);
    }

    [Fact]
    public void Confirm_WithoutItems_ShouldThrowDomainException()
    {
        var order = Order.Create("Carlos");

        Assert.Throws<DomainException>(() => order.Confirm());
    }

    [Fact]
    public void Confirm_WhenAlreadyConfirmed_ShouldBeIdempotent()
    {
        var order = Order.Create("Carlos");
        order.AddItem(CreateProduct(), 1);
        order.Confirm();

        // Segunda chamada NÃO deve lançar exceção — idempotência
        var exception = Record.Exception(() => order.Confirm());
        Assert.Null(exception);
        Assert.Equal(OrderStatus.Confirmed, order.Status);
    }

    [Fact]
    public void Confirm_CanceledOrder_ShouldThrowDomainException()
    {
        var order = Order.Create("Carlos");
        order.AddItem(CreateProduct(), 1);
        order.Cancel();

        Assert.Throws<DomainException>(() => order.Confirm());
    }

    // ─── Cancel ──────────────────────────────────────────────────────────────

    [Fact]
    public void Cancel_CreatedOrder_ShouldChangeStatusToCanceled()
    {
        var order = Order.Create("Lucia");
        order.AddItem(CreateProduct(), 2);

        order.Cancel();

        Assert.Equal(OrderStatus.Canceled, order.Status);
    }

    [Fact]
    public void Cancel_WhenAlreadyCanceled_ShouldBeIdempotent()
    {
        var order = Order.Create("Lucia");
        order.AddItem(CreateProduct(), 1);
        order.Cancel();

        // Segunda chamada NÃO deve lançar exceção — idempotência
        var exception = Record.Exception(() => order.Cancel());
        Assert.Null(exception);
        Assert.Equal(OrderStatus.Canceled, order.Status);
    }

    [Fact]
    public void Cancel_ConfirmedOrder_ShouldThrowDomainException()
    {
        var order = Order.Create("Lucia");
        order.AddItem(CreateProduct(), 1);
        order.Confirm();

        Assert.Throws<DomainException>(() => order.Cancel());
    }
}
