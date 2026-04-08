using Microsoft.Extensions.Logging;
using OrderService.Application.Common;
using OrderService.Application.DTOs;
using OrderService.Application.Interfaces;
using OrderService.Domain.Exceptions;

namespace OrderService.Application.UseCases.Commands;

public class ConfirmOrderUseCase
{
    private readonly IOrderRepository _orderRepository;
    private readonly ILogger<ConfirmOrderUseCase> _logger;

    public ConfirmOrderUseCase(IOrderRepository orderRepository, ILogger<ConfirmOrderUseCase> logger)
    {
        _orderRepository = orderRepository;
        _logger = logger;
    }

    public async Task<Result<OrderResponse>> ExecuteAsync(Guid orderId, CancellationToken ct = default)
    {
        _logger.LogInformation("Confirming order {OrderId}", orderId);

        try
        {
            var order = await _orderRepository.GetByIdWithItemsAsync(orderId, ct);
            if (order is null)
                return Result<OrderResponse>.Failure($"Order {orderId} not found.");

            order.Confirm(); // Idempotente: já confirmado retorna sem erro

            await _orderRepository.SaveChangesAsync(ct);

            _logger.LogInformation("Order {OrderId} confirmed", orderId);
            return Result<OrderResponse>.Success(order.ToResponse());
        }
        catch (DomainException ex)
        {
            _logger.LogWarning("Domain rule violation confirming order {OrderId}: {Message}", orderId, ex.Message);
            return Result<OrderResponse>.Failure(ex.Message);
        }
    }
}

public class CancelOrderUseCase
{
    private readonly IOrderRepository _orderRepository;
    private readonly ILogger<CancelOrderUseCase> _logger;

    public CancelOrderUseCase(IOrderRepository orderRepository, ILogger<CancelOrderUseCase> logger)
    {
        _orderRepository = orderRepository;
        _logger = logger;
    }

    public async Task<Result<OrderResponse>> ExecuteAsync(Guid orderId, CancellationToken ct = default)
    {
        _logger.LogInformation("Canceling order {OrderId}", orderId);

        try
        {
            var order = await _orderRepository.GetByIdWithItemsAsync(orderId, ct);
            if (order is null)
                return Result<OrderResponse>.Failure($"Order {orderId} not found.");

            order.Cancel(); // Idempotente: já cancelado retorna sem erro

            await _orderRepository.SaveChangesAsync(ct);

            _logger.LogInformation("Order {OrderId} canceled", orderId);
            return Result<OrderResponse>.Success(order.ToResponse());
        }
        catch (DomainException ex)
        {
            _logger.LogWarning("Domain rule violation canceling order {OrderId}: {Message}", orderId, ex.Message);
            return Result<OrderResponse>.Failure(ex.Message);
        }
    }
}
