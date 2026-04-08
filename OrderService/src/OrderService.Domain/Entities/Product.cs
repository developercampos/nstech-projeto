using OrderService.Domain.Exceptions;
using OrderService.Domain.ValueObjects;

namespace OrderService.Domain.Entities;

public class Product
{
    public Guid Id { get; private set; }
    public string Name { get; private set; }
    public Money UnitPrice { get; private set; }
    public int AvailableQuantity { get; private set; }

    private Product() { } // EF Core

    public Product(string name, Money unitPrice, int availableQuantity)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("Product name cannot be empty.");
        if (availableQuantity < 0)
            throw new DomainException("Available quantity cannot be negative.");

        Id = Guid.NewGuid();
        Name = name;
        UnitPrice = unitPrice;
        AvailableQuantity = availableQuantity;
    }

    public void ReserveStock(int quantity)
    {
        if (quantity <= 0)
            throw new DomainException("Quantity must be greater than zero.");
        if (quantity > AvailableQuantity)
            throw new DomainException($"Insufficient stock for product '{Name}'. Available: {AvailableQuantity}, Requested: {quantity}.");

        AvailableQuantity -= quantity;
    }

    public void RestoreStock(int quantity)
    {
        if (quantity <= 0)
            throw new DomainException("Quantity must be greater than zero.");

        AvailableQuantity += quantity;
    }
}
