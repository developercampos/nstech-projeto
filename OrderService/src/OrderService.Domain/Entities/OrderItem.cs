using OrderService.Domain.Exceptions;
using OrderService.Domain.ValueObjects;

namespace OrderService.Domain.Entities;

public class OrderItem
{
    public Guid Id { get; private set; }
    public Guid OrderId { get; private set; }
    public Guid ProductId { get; private set; }
    public string ProductName { get; private set; }
    public int Quantity { get; private set; }
    public Money UnitPrice { get; private set; }
    public Money TotalPrice => UnitPrice.Multiply(Quantity);

    // Navigation
    public Product Product { get; private set; }

    private OrderItem() { } // EF Core

    internal OrderItem(Guid orderId, Product product, int quantity)
    {
        if (quantity <= 0)
            throw new DomainException("Item quantity must be greater than zero.");

        Id = Guid.NewGuid();
        OrderId = orderId;
        ProductId = product.Id;
        ProductName = product.Name;
        Quantity = quantity;
        UnitPrice = product.UnitPrice;
    }
}
