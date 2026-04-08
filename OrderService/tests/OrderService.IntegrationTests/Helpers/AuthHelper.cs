using System.Net.Http.Json;
using System.Text.Json;

namespace OrderService.IntegrationTests.Helpers;

public static class AuthHelper
{
    public static async Task<string> GetTokenAsync(HttpClient client)
    {
        var response = await client.PostAsJsonAsync("/auth/token", new
        {
            username = "admin",
            password = "admin123"
        });

        response.EnsureSuccessStatusCode();

        var json = await response.Content.ReadAsStringAsync();
        var doc = JsonDocument.Parse(json);
        return doc.RootElement.GetProperty("token").GetString()!;
    }

    public static async Task AuthorizeAsync(HttpClient client)
    {
        var token = await GetTokenAsync(client);
        client.DefaultRequestHeaders.Authorization =
            new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
    }
}
