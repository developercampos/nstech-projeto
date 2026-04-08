using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using OrderService.Domain.Entities;
using OrderService.Domain.ValueObjects;

namespace OrderService.Infrastructure.Persistence;

public static class DbSeeder
{
    public static async Task SeedAsync(AppDbContext context, ILogger logger)
    {
        await context.Database.MigrateAsync();

        if (await context.Products.AnyAsync()) return;

        logger.LogInformation("Seeding products...");

        var products = new List<Product>
        {
            new("Notebook Dell XPS 15", new Money(8999.99m), 10),
            new("Mouse Logitech MX Master 3", new Money(499.90m), 50),
            new("Teclado Mecânico Keychron K2", new Money(699.00m), 30),
            new("Monitor LG 27\" 4K", new Money(3299.00m), 15),
            new("Headset Sony WH-1000XM5", new Money(1899.00m), 25),
        };

        context.Products.AddRange(products);
        await context.SaveChangesAsync();

        logger.LogInformation("Seeded {Count} products", products.Count);
    }
}
