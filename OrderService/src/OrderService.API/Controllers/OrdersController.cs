using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OrderService.API.Middleware;
using OrderService.Application.DTOs;
using OrderService.Application.UseCases.Commands;
using OrderService.Application.UseCases.Queries;

namespace OrderService.API.Controllers;

[ApiController]
[Route("orders")]
[Authorize]
public class OrdersController : ControllerBase
{
    private readonly CreateOrderUseCase _createOrder;
    private readonly ConfirmOrderUseCase _confirmOrder;
    private readonly CancelOrderUseCase _cancelOrder;
    private readonly GetOrderByIdUseCase _getOrderById;
    private readonly ListOrdersUseCase _listOrders;
    private readonly IValidator<CreateOrderRequest> _createValidator;

    public OrdersController(
        CreateOrderUseCase createOrder,
        ConfirmOrderUseCase confirmOrder,
        CancelOrderUseCase cancelOrder,
        GetOrderByIdUseCase getOrderById,
        ListOrdersUseCase listOrders,
        IValidator<CreateOrderRequest> createValidator)
    {
        _createOrder = createOrder;
        _confirmOrder = confirmOrder;
        _cancelOrder = cancelOrder;
        _getOrderById = getOrderById;
        _listOrders = listOrders;
        _createValidator = createValidator;
    }

    /// <summary>Cria um novo pedido</summary>
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateOrderRequest request, CancellationToken ct)
    {
        var errors = await _createValidator.ValidateAsync(request);
        if (errors is not null) return BadRequest(new { errors });

        var result = await _createOrder.ExecuteAsync(request, ct);
        if (!result.IsSuccess) return BadRequest(new { error = result.Error });
        return CreatedAtAction(nameof(GetById), new { id = result.Value!.Id }, result.Value);
    }

    /// <summary>Confirma um pedido (idempotente)</summary>
    [HttpPost("{id:guid}/confirm")]
    public async Task<IActionResult> Confirm(Guid id, CancellationToken ct)
    {
        var result = await _confirmOrder.ExecuteAsync(id, ct);
        if (!result.IsSuccess) return BadRequest(new { error = result.Error });
        return Ok(result.Value);
    }

    /// <summary>Cancela um pedido (idempotente)</summary>
    [HttpPost("{id:guid}/cancel")]
    public async Task<IActionResult> Cancel(Guid id, CancellationToken ct)
    {
        var result = await _cancelOrder.ExecuteAsync(id, ct);
        if (!result.IsSuccess) return BadRequest(new { error = result.Error });
        return Ok(result.Value);
    }

    /// <summary>Busca pedido por ID</summary>
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
    {
        var result = await _getOrderById.ExecuteAsync(id, ct);
        if (!result.IsSuccess) return NotFound(new { error = result.Error });
        return Ok(result.Value);
    }

    /// <summary>Lista pedidos com paginação</summary>
    [HttpGet]
    public async Task<IActionResult> List(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken ct = default)
    {
        var result = await _listOrders.ExecuteAsync(page, pageSize, ct);
        return Ok(result.Value);
    }
}
