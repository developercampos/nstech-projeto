using OrderService.Application.DTOs;
using OrderService.Domain.Entities;

namespace OrderService.Application;

public static class OrderMapper
{
    public static OrderResponse ToResponse(this Order order) => new(
        order.Id,
        order.CustomerName,
        order.Status.ToString(),
        order.Total.Amount,
        order.Total.Currency,
        order.CreatedAt,
        order.UpdatedAt,
        order.Items.Select(i => new OrderItemResponse(
            i.ProductId,
            i.ProductName,
            i.Quantity,
            i.UnitPrice.Amount,
            i.TotalPrice.Amount)).ToList());
}
