using System.Net;
using System.Net.Http.Json;
using Microsoft.Extensions.DependencyInjection;
using ProductAPI.Application.DTOs;
using ProductAPI.Application.Common;
using ProductAPI.Infrastructure.Persistence;

namespace ProductAPI.IntegrationTests;

public class ProductsIntegrationTests : IClassFixture<ProductApiFactory>
{
    private readonly HttpClient _client;

    public ProductsIntegrationTests(ProductApiFactory factory)
    {
        _client = factory.CreateClient();
    }

    private async Task<string> GetAdminTokenAsync()
    {
        var loginReq = new LoginRequest("admin@productapi.com", "Admin@1234");
        var loginRes = await _client.PostAsJsonAsync("/api/v1/auth/login", loginReq);
        var body     = await loginRes.Content.ReadFromJsonAsync<ApiResponse<AuthResponse>>();
        return body?.Data?.AccessToken ?? string.Empty;
    }

    [Fact]
    public async Task GetAll_ReturnsOk_WhenAuthenticated()
    {
        var token = await GetAdminTokenAsync();
        _client.DefaultRequestHeaders.Authorization =
            new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

        var response = await _client.GetAsync("/api/v1/products");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task GetAll_ReturnsUnauthorized_WhenNoToken()
    {
        _client.DefaultRequestHeaders.Authorization = null;
        var response = await _client.GetAsync("/api/v1/products");
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Create_ReturnsCreated_WhenAdminAuthenticated()
    {
        var token = await GetAdminTokenAsync();
        _client.DefaultRequestHeaders.Authorization =
            new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

        var request  = new CreateProductRequest("Integration Test Product", null);
        var response = await _client.PostAsJsonAsync("/api/v1/products", request);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }

    [Fact]
    public async Task GetById_Returns404_WhenProductNotFound()
    {
        var token = await GetAdminTokenAsync();
        _client.DefaultRequestHeaders.Authorization =
            new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

        var response = await _client.GetAsync("/api/v1/products/9999");
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
