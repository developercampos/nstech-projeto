using Microsoft.Extensions.Logging;
using OrderService.Application.Common;
using OrderService.Application.DTOs;
using OrderService.Application.Interfaces;
using OrderService.Domain.Entities;
using OrderService.Domain.Exceptions;

namespace OrderService.Application.UseCases.Commands;

public class CreateOrderUseCase
{
    private readonly IOrderRepository _orderRepository;
    private readonly IProductRepository _productRepository;
    private readonly ILogger<CreateOrderUseCase> _logger;

    public CreateOrderUseCase(
        IOrderRepository orderRepository,
        IProductRepository productRepository,
        ILogger<CreateOrderUseCase> logger)
    {
        _orderRepository = orderRepository;
        _productRepository = productRepository;
        _logger = logger;
    }

    public async Task<Result<OrderResponse>> ExecuteAsync(CreateOrderRequest request, CancellationToken ct = default)
    {
        _logger.LogInformation("Creating order for customer {CustomerName}", request.CustomerName);

        try
        {
            if (request.Items == null || !request.Items.Any())
                return Result<OrderResponse>.Failure("Order must have at least one item.");

            var productIds = request.Items.Select(i => i.ProductId).Distinct();
            var products = (await _productRepository.GetByIdsAsync(productIds, ct))
                .ToDictionary(p => p.Id);

            var missingProducts = productIds.Where(id => !products.ContainsKey(id)).ToList();
            if (missingProducts.Any())
                return Result<OrderResponse>.Failure($"Products not found: {string.Join(", ", missingProducts)}");

            var order = Order.Create(request.CustomerName);

            foreach (var item in request.Items)
                order.AddItem(products[item.ProductId], item.Quantity);

            await _orderRepository.AddAsync(order, ct);
            await _orderRepository.SaveChangesAsync(ct);

            _logger.LogInformation("Order {OrderId} created successfully", order.Id);

            return Result<OrderResponse>.Success(order.ToResponse());
        }
        catch (DomainException ex)
        {
            _logger.LogWarning("Domain rule violation while creating order: {Message}", ex.Message);
            return Result<OrderResponse>.Failure(ex.Message);
        }
    }
}
