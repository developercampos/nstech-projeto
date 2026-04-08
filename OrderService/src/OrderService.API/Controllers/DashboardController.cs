using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OrderService.Application.UseCases.Queries;

namespace OrderService.API.Controllers;

[ApiController]
[Route("dashboard")]
[Authorize]
public class DashboardController : ControllerBase
{
    private readonly GetOrderSummaryUseCase _summary;

    public DashboardController(GetOrderSummaryUseCase summary) => _summary = summary;

    /// <summary>Resumo de pedidos: totais por status e receita confirmada</summary>
    [HttpGet("summary")]
    public async Task<IActionResult> Summary(CancellationToken ct)
    {
        var result = await _summary.ExecuteAsync(ct);
        return Ok(result);
    }
}
