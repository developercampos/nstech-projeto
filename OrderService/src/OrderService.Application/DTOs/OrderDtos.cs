namespace OrderService.Application.DTOs;

// Requests
public record CreateOrderRequest(string CustomerName, List<OrderItemRequest> Items);
public record OrderItemRequest(Guid ProductId, int Quantity);

// Responses
public record OrderResponse(
    Guid Id,
    string CustomerName,
    string Status,
    decimal Total,
    string Currency,
    DateTime CreatedAt,
    DateTime? UpdatedAt,
    List<OrderItemResponse> Items);

public record OrderItemResponse(
    Guid ProductId,
    string ProductName,
    int Quantity,
    decimal UnitPrice,
    decimal TotalPrice);

public record PagedResponse<T>(IEnumerable<T> Items, int Page, int PageSize, int Total)
{
    public int TotalPages => (int)Math.Ceiling((double)Total / PageSize);
}
