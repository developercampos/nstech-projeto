using OrderService.Application.Interfaces;
using OrderService.Infrastructure.Persistence;

namespace OrderService.Infrastructure;

/// <summary>
/// Agrupa operações de banco em uma única transação.
/// Garante que SaveChanges seja chamado uma única vez ao final do use case,
/// evitando commits parciais em caso de falha intermediária.
/// </summary>
public class UnitOfWork : IUnitOfWork
{
    private readonly AppDbContext _context;

    public UnitOfWork(AppDbContext context) => _context = context;

    public Task<int> CommitAsync(CancellationToken ct = default) =>
        _context.SaveChangesAsync(ct);
}
