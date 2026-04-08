namespace OrderService.Application.Interfaces;

/// <summary>
/// Interface no Application layer — mantém a dependência invertida.
/// A implementação fica na Infrastructure, mas os use cases dependem
/// apenas desta abstração.
/// </summary>
public interface IUnitOfWork
{
    Task<int> CommitAsync(CancellationToken ct = default);
}
