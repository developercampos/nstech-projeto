using OrderService.Domain.Events;

namespace OrderService.Domain.Common;

/// <summary>
/// Base class para aggregates. Suporta coleta de domain events
/// para futura integração com outbox pattern ou MediatR.
/// </summary>
public abstract class AggregateRoot
{
    private readonly List<IDomainEvent> _domainEvents = new();

    public IReadOnlyCollection<IDomainEvent> DomainEvents => _domainEvents.AsReadOnly();

    protected void AddDomainEvent(IDomainEvent domainEvent) =>
        _domainEvents.Add(domainEvent);

    public void ClearDomainEvents() =>
        _domainEvents.Clear();
}
