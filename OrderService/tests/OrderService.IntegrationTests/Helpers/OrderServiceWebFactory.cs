using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using OrderService.Domain.Entities;
using OrderService.Domain.ValueObjects;
using OrderService.Infrastructure.Persistence;

namespace OrderService.IntegrationTests.Helpers;

/// <summary>
/// Factory que substitui o banco real por InMemory para testes de integração.
/// Garante isolamento — cada test class recebe um banco limpo.
/// </summary>
public class OrderServiceWebFactory : WebApplicationFactory<Program>
{
    private readonly string _dbName = Guid.NewGuid().ToString();

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureServices(services =>
        {
            // Remove o DbContext real (Postgres)
            services.RemoveAll<DbContextOptions<AppDbContext>>();
            services.RemoveAll<AppDbContext>();

            // Registra InMemory para os testes
            services.AddDbContext<AppDbContext>(opts =>
                opts.UseInMemoryDatabase(_dbName));

            // Garante banco criado + seed de produto
            var sp = services.BuildServiceProvider();
            using var scope = sp.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            db.Database.EnsureCreated();
            SeedTestData(db);
        });

        builder.UseEnvironment("Development");
    }

    private static void SeedTestData(AppDbContext db)
    {
        if (db.Products.Any()) return;

        db.Products.AddRange(
            new Product("Notebook Test", new Money(1000m), 50),
            new Product("Mouse Test", new Money(100m), 100),
            new Product("Teclado Test", new Money(200m), 30)
        );
        db.SaveChanges();
    }
}
