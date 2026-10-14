using System.Net.Http.Headers;

namespace EmployeeAdminPortal.Services;

public class PharmaPOSService
{
    private readonly IHttpClientFactory _factory;
    private readonly KeycloakTokenService _tokenService;

    public PharmaPOSService(IHttpClientFactory factory, KeycloakTokenService tokenService)
    {
        _factory = factory;
        _tokenService = tokenService;
    }

    private async Task<HttpClient> GetClientAsync()
    {
        var token = await _tokenService.GetTokenAsync();
        var client = _factory.CreateClient("pharmapos");
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        return client;
    }

    public async Task<string> GetUsersAsync()
    {
        var client = await GetClientAsync();
        var response = await client.GetAsync("api/admin/users");
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadAsStringAsync();
    }

    public async Task<string> GetSalesAsync()
    {
        var client = await GetClientAsync();
        var response = await client.GetAsync("api/admin/sales");
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadAsStringAsync();
    }

    public async Task<string> GetRawTokenAsync()
    {
        return await _tokenService.GetTokenAsync();
    }
}