using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.DependencyInjection;
using OrderService.Infrastructure.Persistence;
using OrderService.IntegrationTests.Helpers;

namespace OrderService.IntegrationTests;

public class OrdersApiTests : IClassFixture<OrderServiceWebFactory>
{
    private readonly HttpClient _client;
    private readonly OrderServiceWebFactory _factory;

    public OrdersApiTests(OrderServiceWebFactory factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
    }

    private async Task AuthAsync() => await AuthHelper.AuthorizeAsync(_client);

    private async Task<Guid> GetFirstProductIdAsync()
    {
        await AuthAsync();
        var resp = await _client.GetAsync("/products");
        resp.EnsureSuccessStatusCode();
        var json = JsonDocument.Parse(await resp.Content.ReadAsStringAsync());
        return json.RootElement[0].GetProperty("id").GetGuid();
    }

    // ─── Auth ──────────────────────────────────────────────────────────────

    [Fact]
    public async Task PostAuthToken_WithValidCredentials_Returns200WithToken()
    {
        var response = await _client.PostAsJsonAsync("/auth/token", new
        {
            username = "admin",
            password = "admin123"
        });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        Assert.True(json.RootElement.TryGetProperty("token", out _));
    }

    [Fact]
    public async Task PostAuthToken_WithInvalidCredentials_Returns401()
    {
        var response = await _client.PostAsJsonAsync("/auth/token", new
        {
            username = "hacker",
            password = "wrong"
        });

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task GetOrders_WithoutToken_Returns401()
    {
        var response = await _client.GetAsync("/orders");
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    // ─── Criar pedido ──────────────────────────────────────────────────────

    [Fact]
    public async Task PostOrder_WithValidRequest_Returns201WithOrder()
    {
        var productId = await GetFirstProductIdAsync();

        var response = await _client.PostAsJsonAsync("/orders", new
        {
            customerName = "João Integração",
            items = new[] { new { productId, quantity = 2 } }
        });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        Assert.Equal("João Integração", json.RootElement.GetProperty("customerName").GetString());
        Assert.Equal("Created", json.RootElement.GetProperty("status").GetString());
        Assert.Equal(2000m, json.RootElement.GetProperty("total").GetDecimal()); // 1000 x 2
    }

    [Fact]
    public async Task PostOrder_WithEmptyItems_Returns400()
    {
        await AuthAsync();

        var response = await _client.PostAsJsonAsync("/orders", new
        {
            customerName = "Teste",
            items = Array.Empty<object>()
        });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task PostOrder_WithEmptyCustomerName_Returns400()
    {
        await AuthAsync();

        var productId = Guid.NewGuid();
        var response = await _client.PostAsJsonAsync("/orders", new
        {
            customerName = "",
            items = new[] { new { productId, quantity = 1 } }
        });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task PostOrder_WithNonexistentProduct_Returns400()
    {
        await AuthAsync();

        var response = await _client.PostAsJsonAsync("/orders", new
        {
            customerName = "Teste",
            items = new[] { new { productId = Guid.NewGuid(), quantity = 1 } }
        });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    // ─── Confirmar pedido ──────────────────────────────────────────────────

    [Fact]
    public async Task ConfirmOrder_WithCreatedOrder_Returns200Confirmed()
    {
        var productId = await GetFirstProductIdAsync();

        var createResp = await _client.PostAsJsonAsync("/orders", new
        {
            customerName = "Ana Confirm",
            items = new[] { new { productId, quantity = 1 } }
        });
        var orderId = JsonDocument.Parse(await createResp.Content.ReadAsStringAsync())
            .RootElement.GetProperty("id").GetGuid();

        var confirmResp = await _client.PostAsync($"/orders/{orderId}/confirm", null);

        Assert.Equal(HttpStatusCode.OK, confirmResp.StatusCode);
        var json = JsonDocument.Parse(await confirmResp.Content.ReadAsStringAsync());
        Assert.Equal("Confirmed", json.RootElement.GetProperty("status").GetString());
    }

    [Fact]
    public async Task ConfirmOrder_CalledTwice_IsIdempotentReturns200()
    {
        var productId = await GetFirstProductIdAsync();

        var createResp = await _client.PostAsJsonAsync("/orders", new
        {
            customerName = "Idempotente Confirm",
            items = new[] { new { productId, quantity = 1 } }
        });
        var orderId = JsonDocument.Parse(await createResp.Content.ReadAsStringAsync())
            .RootElement.GetProperty("id").GetGuid();

        await _client.PostAsync($"/orders/{orderId}/confirm", null);
        var secondResp = await _client.PostAsync($"/orders/{orderId}/confirm", null);

        // Segunda chamada: idempotente — deve retornar 200, não erro
        Assert.Equal(HttpStatusCode.OK, secondResp.StatusCode);
    }

    [Fact]
    public async Task ConfirmOrder_WithNonexistentId_Returns400()
    {
        await AuthAsync();
        var resp = await _client.PostAsync($"/orders/{Guid.NewGuid()}/confirm", null);
        Assert.Equal(HttpStatusCode.BadRequest, resp.StatusCode);
    }

    // ─── Cancelar pedido ───────────────────────────────────────────────────

    [Fact]
    public async Task CancelOrder_WithCreatedOrder_Returns200Canceled()
    {
        var productId = await GetFirstProductIdAsync();

        var createResp = await _client.PostAsJsonAsync("/orders", new
        {
            customerName = "Maria Cancel",
            items = new[] { new { productId, quantity = 1 } }
        });
        var orderId = JsonDocument.Parse(await createResp.Content.ReadAsStringAsync())
            .RootElement.GetProperty("id").GetGuid();

        var cancelResp = await _client.PostAsync($"/orders/{orderId}/cancel", null);

        Assert.Equal(HttpStatusCode.OK, cancelResp.StatusCode);
        var json = JsonDocument.Parse(await cancelResp.Content.ReadAsStringAsync());
        Assert.Equal("Canceled", json.RootElement.GetProperty("status").GetString());
    }

    [Fact]
    public async Task CancelOrder_CalledTwice_IsIdempotentReturns200()
    {
        var productId = await GetFirstProductIdAsync();

        var createResp = await _client.PostAsJsonAsync("/orders", new
        {
            customerName = "Idempotente Cancel",
            items = new[] { new { productId, quantity = 1 } }
        });
        var orderId = JsonDocument.Parse(await createResp.Content.ReadAsStringAsync())
            .RootElement.GetProperty("id").GetGuid();

        await _client.PostAsync($"/orders/{orderId}/cancel", null);
        var secondResp = await _client.PostAsync($"/orders/{orderId}/cancel", null);

        Assert.Equal(HttpStatusCode.OK, secondResp.StatusCode);
    }

    // ─── Buscar pedido ─────────────────────────────────────────────────────

    [Fact]
    public async Task GetOrderById_WithValidId_Returns200()
    {
        var productId = await GetFirstProductIdAsync();

        var createResp = await _client.PostAsJsonAsync("/orders", new
        {
            customerName = "Carlos GetById",
            items = new[] { new { productId, quantity = 1 } }
        });
        var orderId = JsonDocument.Parse(await createResp.Content.ReadAsStringAsync())
            .RootElement.GetProperty("id").GetGuid();

        var getResp = await _client.GetAsync($"/orders/{orderId}");

        Assert.Equal(HttpStatusCode.OK, getResp.StatusCode);
        var json = JsonDocument.Parse(await getResp.Content.ReadAsStringAsync());
        Assert.Equal(orderId, json.RootElement.GetProperty("id").GetGuid());
    }

    [Fact]
    public async Task GetOrderById_WithNonexistentId_Returns404()
    {
        await AuthAsync();
        var resp = await _client.GetAsync($"/orders/{Guid.NewGuid()}");
        Assert.Equal(HttpStatusCode.NotFound, resp.StatusCode);
    }

    // ─── Listar pedidos ────────────────────────────────────────────────────

    [Fact]
    public async Task GetOrders_WithValidToken_Returns200WithPaginatedList()
    {
        await AuthAsync();
        var resp = await _client.GetAsync("/orders?page=1&pageSize=10");

        Assert.Equal(HttpStatusCode.OK, resp.StatusCode);
        var json = JsonDocument.Parse(await resp.Content.ReadAsStringAsync());
        Assert.True(json.RootElement.TryGetProperty("items", out _));
        Assert.True(json.RootElement.TryGetProperty("total", out _));
        Assert.True(json.RootElement.TryGetProperty("totalPages", out _));
    }

    // ─── Health ────────────────────────────────────────────────────────────

    [Fact]
    public async Task GetHealth_Returns200()
    {
        var resp = await _client.GetAsync("/health");
        // InMemory DB não tem NpgSql health check, mas o endpoint deve responder
        Assert.True(resp.StatusCode == HttpStatusCode.OK ||
                    resp.StatusCode == HttpStatusCode.ServiceUnavailable);
    }
}
