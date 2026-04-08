using Microsoft.Extensions.Logging;
using OrderService.Application.Common;
using OrderService.Application.DTOs;
using OrderService.Application.Interfaces;

namespace OrderService.Application.UseCases.Queries;

public class GetOrderByIdUseCase
{
    private readonly IOrderRepository _orderRepository;
    private readonly ILogger<GetOrderByIdUseCase> _logger;

    public GetOrderByIdUseCase(IOrderRepository orderRepository, ILogger<GetOrderByIdUseCase> logger)
    {
        _orderRepository = orderRepository;
        _logger = logger;
    }

    public async Task<Result<OrderResponse>> ExecuteAsync(Guid orderId, CancellationToken ct = default)
    {
        var order = await _orderRepository.GetByIdWithItemsAsync(orderId, ct);
        if (order is null)
        {
            _logger.LogWarning("Order {OrderId} not found", orderId);
            return Result<OrderResponse>.Failure($"Order {orderId} not found.");
        }

        return Result<OrderResponse>.Success(order.ToResponse());
    }
}

public class ListOrdersUseCase
{
    private readonly IOrderRepository _orderRepository;

    public ListOrdersUseCase(IOrderRepository orderRepository) => _orderRepository = orderRepository;

    public async Task<Result<PagedResponse<OrderResponse>>> ExecuteAsync(int page, int pageSize, CancellationToken ct = default)
    {
        if (page < 1) page = 1;
        if (pageSize < 1 || pageSize > 100) pageSize = 20;

        var (orders, total) = await _orderRepository.ListAsync(page, pageSize, ct);
        var responses = orders.Select(o => o.ToResponse()).ToList();

        return Result<PagedResponse<OrderResponse>>.Success(new PagedResponse<OrderResponse>(responses, page, pageSize, total));
    }
}
