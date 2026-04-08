using OrderService.Domain.Common;
using OrderService.Domain.Enums;
using OrderService.Domain.Events;
using OrderService.Domain.Exceptions;
using OrderService.Domain.ValueObjects;

namespace OrderService.Domain.Entities;

public class Order : AggregateRoot
{
    private readonly List<OrderItem> _items = new();

    public Guid Id { get; private set; }
    public string CustomerName { get; private set; } = default!;
    public OrderStatus Status { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }

    public IReadOnlyCollection<OrderItem> Items => _items.AsReadOnly();

    public Money Total => _items
        .Aggregate(Money.Zero(), (acc, item) => acc.Add(item.TotalPrice));

    private Order() { } // EF Core

    public static Order Create(string customerName)
    {
        if (string.IsNullOrWhiteSpace(customerName))
            throw new DomainException("Customer name cannot be empty.");

        var order = new Order
        {
            Id = Guid.NewGuid(),
            CustomerName = customerName,
            Status = OrderStatus.Created,
            CreatedAt = DateTime.UtcNow
        };

        order.AddDomainEvent(new OrderCreatedEvent(order.Id, customerName, 0));
        return order;
    }

    public void AddItem(Product product, int quantity)
    {
        EnsureStatus(OrderStatus.Created, "add items to");

        if (quantity <= 0)
            throw new DomainException("Quantity must be greater than zero.");

        product.ReserveStock(quantity);

        var existingItem = _items.FirstOrDefault(i => i.ProductId == product.Id);
        if (existingItem is not null)
            _items.Remove(existingItem);

        _items.Add(new OrderItem(Id, product, quantity));
        UpdatedAt = DateTime.UtcNow;
    }

    public void Confirm()
    {
        // Idempotência: já confirmado, retorna sem erro
        if (Status == OrderStatus.Confirmed) return;

        if (Status == OrderStatus.Canceled)
            throw new DomainException("Cannot confirm a canceled order.");

        if (!_items.Any())
            throw new DomainException("Cannot confirm an order without items.");

        Status = OrderStatus.Confirmed;
        UpdatedAt = DateTime.UtcNow;

        AddDomainEvent(new OrderConfirmedEvent(Id, Total.Amount));
    }

    public void Cancel()
    {
        // Idempotência: já cancelado, retorna sem erro
        if (Status == OrderStatus.Canceled) return;

        if (Status == OrderStatus.Confirmed)
            throw new DomainException("Cannot cancel a confirmed order.");

        foreach (var item in _items)
            item.Product?.RestoreStock(item.Quantity);

        Status = OrderStatus.Canceled;
        UpdatedAt = DateTime.UtcNow;

        AddDomainEvent(new OrderCanceledEvent(Id));
    }

    private void EnsureStatus(OrderStatus expected, string operation)
    {
        if (Status != expected)
            throw new DomainException($"Cannot {operation} an order with status '{Status}'.");
    }
}
