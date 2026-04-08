using Microsoft.EntityFrameworkCore;
using OrderService.Domain.Enums;
using OrderService.Infrastructure.Persistence;

namespace OrderService.Application.UseCases.Queries;

public record OrderSummaryResponse(
    int TotalOrders,
    int Created,
    int Confirmed,
    int Canceled,
    decimal TotalRevenue,
    string Currency,
    DateTime GeneratedAt);

public class GetOrderSummaryUseCase
{
    private readonly AppDbContext _context;

    public GetOrderSummaryUseCase(AppDbContext context) => _context = context;

    public async Task<OrderSummaryResponse> ExecuteAsync(CancellationToken ct = default)
    {
        var orders = await _context.Orders
            .AsNoTracking()
            .Include(o => o.Items)
            .ToListAsync(ct);

        var confirmed = orders.Where(o => o.Status == OrderStatus.Confirmed).ToList();

        return new OrderSummaryResponse(
            TotalOrders: orders.Count,
            Created: orders.Count(o => o.Status == OrderStatus.Created),
            Confirmed: confirmed.Count,
            Canceled: orders.Count(o => o.Status == OrderStatus.Canceled),
            TotalRevenue: confirmed.Sum(o => o.Total.Amount),
            Currency: "BRL",
            GeneratedAt: DateTime.UtcNow);
    }
}
