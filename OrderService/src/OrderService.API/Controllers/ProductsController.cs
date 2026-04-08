using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OrderService.Infrastructure.Persistence;

namespace OrderService.API.Controllers;

[ApiController]
[Route("products")]
[Authorize]
public class ProductsController : ControllerBase
{
    private readonly AppDbContext _context;

    public ProductsController(AppDbContext context) => _context = context;

    /// <summary>Lista todos os produtos disponíveis (use os IDs para criar pedidos)</summary>
    [HttpGet]
    public async Task<IActionResult> List(CancellationToken ct)
    {
        var products = await _context.Products
            .AsNoTracking()
            .Select(p => new
            {
                p.Id,
                p.Name,
                UnitPrice = p.UnitPrice.Amount,
                Currency = p.UnitPrice.Currency,
                p.AvailableQuantity
            })
            .ToListAsync(ct);

        return Ok(products);
    }
}
