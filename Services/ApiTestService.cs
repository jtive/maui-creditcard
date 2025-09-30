using System.Text.Json;

namespace MauiAppPersonalInfo.Services;

public class ApiTestService
{
    private readonly HttpClient _httpClient;

    public ApiTestService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<string> TestConnectionAsync()
    {
        var results = new List<string>();
        var endpoints = new[] { "/", "/api/health", "/health", "/api/Health", "/Health" };
        
        foreach (var endpoint in endpoints)
        {
            try
            {
                var response = await _httpClient.GetAsync(endpoint);
                var content = await response.Content.ReadAsStringAsync();
                
                results.Add($"Endpoint: {endpoint}\nStatus: {response.StatusCode}\nResponse: {content.Substring(0, Math.Min(200, content.Length))}...");
            }
            catch (Exception ex)
            {
                results.Add($"Endpoint: {endpoint}\nError: {ex.Message}");
            }
        }
        
        return string.Join("\n\n", results);
    }

    public async Task<string> TestPersonsEndpointAsync()
    {
        var results = new List<string>();
        var endpoints = new[] { "/api/persons", "/api/Person", "/persons", "/Person" };
        
        foreach (var endpoint in endpoints)
        {
            try
            {
                var response = await _httpClient.GetAsync(endpoint);
                var content = await response.Content.ReadAsStringAsync();
                
                results.Add($"Endpoint: {endpoint}\nStatus: {response.StatusCode}\nResponse Length: {content.Length} characters\nContent: {content.Substring(0, Math.Min(200, content.Length))}...");
            }
            catch (Exception ex)
            {
                results.Add($"Endpoint: {endpoint}\nError: {ex.Message}");
            }
        }
        
        return string.Join("\n\n", results);
    }
}
