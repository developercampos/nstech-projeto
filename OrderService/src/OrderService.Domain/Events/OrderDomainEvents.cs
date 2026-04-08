namespace OrderService.Domain.Events;

/// <summary>
/// Marcador para eventos de domínio.
/// Permite futura integração com MediatR, outbox pattern ou mensageria.
/// </summary>
public interface IDomainEvent
{
    Guid Id { get; }
    DateTime OccurredAt { get; }
}

public record OrderCreatedEvent(Guid OrderId, string CustomerName, decimal Total) : IDomainEvent
{
    public Guid Id { get; } = Guid.NewGuid();
    public DateTime OccurredAt { get; } = DateTime.UtcNow;
}

public record OrderConfirmedEvent(Guid OrderId, decimal Total) : IDomainEvent
{
    public Guid Id { get; } = Guid.NewGuid();
    public DateTime OccurredAt { get; } = DateTime.UtcNow;
}

public record OrderCanceledEvent(Guid OrderId) : IDomainEvent
{
    public Guid Id { get; } = Guid.NewGuid();
    public DateTime OccurredAt { get; } = DateTime.UtcNow;
}
