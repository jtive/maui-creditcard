using System.Text;
using System.Text.Json;
using MauiAppPersonalInfo.Models;
using Microsoft.Extensions.Logging;

namespace MauiAppPersonalInfo.Services;

public class PersonalInfoApiService : IPersonalInfoApiService
{
    private readonly HttpClient _httpClient;
    private readonly JsonSerializerOptions _jsonOptions;
    private readonly ILogger<PersonalInfoApiService>? _logger;

    public PersonalInfoApiService(HttpClient httpClient, ILogger<PersonalInfoApiService>? logger = null)
    {
        _httpClient = httpClient;
        _logger = logger;
        _jsonOptions = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            PropertyNameCaseInsensitive = true
        };
    }

    // Person operations
    public async Task<IEnumerable<PersonDto>> GetPersonsAsync()
    {
        try
        {
            // Try different possible endpoints
            var endpoints = new[] { "/api/persons", "/api/Person", "/persons", "/Person" };
            
            foreach (var endpoint in endpoints)
            {
                try
                {
                    _logger?.LogInformation("GET {Endpoint}", endpoint);
                    var response = await _httpClient.GetAsync(endpoint);
                    if (response.IsSuccessStatusCode)
                    {
                        var json = await response.Content.ReadAsStringAsync();
                        _logger?.LogInformation("GET {Endpoint} -> {StatusCode}, {Length} bytes", endpoint, (int)response.StatusCode, json?.Length ?? 0);
                        if (string.IsNullOrWhiteSpace(json)) return new List<PersonDto>();
                        return JsonSerializer.Deserialize<IEnumerable<PersonDto>>(json, _jsonOptions) ?? new List<PersonDto>();
                    }
                    else
                    {
                        _logger?.LogWarning("GET {Endpoint} -> {StatusCode}", endpoint, (int)response.StatusCode);
                    }
                }
                catch
                {
                    // Try next endpoint
                    continue;
                }
            }
            
            throw new Exception("All person endpoints returned errors. Check API documentation for correct endpoint.");
        }
        catch (HttpRequestException ex)
        {
            throw new Exception($"Network error: {ex.Message}", ex);
        }
        catch (TaskCanceledException ex)
        {
            throw new Exception($"Request timeout: {ex.Message}", ex);
        }
    }

    public async Task<PersonDto?> GetPersonAsync(Guid id)
    {
        var endpoints = new[] { $"/api/persons/{id}", $"/api/Person/{id}", $"/persons/{id}", $"/Person/{id}" };
        foreach (var url in endpoints)
        {
            try
            {
                _logger?.LogInformation("GET {Url}", url);
                var response = await _httpClient.GetAsync(url);
                if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                {
                    _logger?.LogWarning("GET {Url} -> 404 Not Found", url);
                    continue;
                }
                if (!response.IsSuccessStatusCode)
                {
                    _logger?.LogWarning("GET {Url} -> {StatusCode}", url, (int)response.StatusCode);
                    continue;
                }
                var json = await response.Content.ReadAsStringAsync();
                _logger?.LogInformation("GET {Url} -> {StatusCode}, {Length} bytes", url, (int)response.StatusCode, json?.Length ?? 0);
                if (string.IsNullOrWhiteSpace(json)) return null;
                return JsonSerializer.Deserialize<PersonDto>(json, _jsonOptions);
            }
            catch (Exception ex)
            {
                _logger?.LogWarning(ex, "GET {Url} failed, trying next endpoint", url);
                continue;
            }
        }
        throw new Exception("All person detail endpoints returned errors. Check API documentation for correct endpoint.");
    }

    public async Task<PersonDto> CreatePersonAsync(CreatePersonDto person)
    {
        var json = JsonSerializer.Serialize(person, _jsonOptions);
        var content = new StringContent(json, Encoding.UTF8, "application/json");
        var url = "/api/persons";
        _logger?.LogInformation("POST {Url} body-length={Length}", url, json?.Length ?? 0);
        var response = await _httpClient.PostAsync(url, content);
        response.EnsureSuccessStatusCode();
        var responseJson = await response.Content.ReadAsStringAsync();
        _logger?.LogInformation("POST {Url} -> {StatusCode}, {Length} bytes", url, (int)response.StatusCode, responseJson?.Length ?? 0);
        if (string.IsNullOrWhiteSpace(responseJson)) return new PersonDto();
        return JsonSerializer.Deserialize<PersonDto>(responseJson, _jsonOptions) ?? new PersonDto();
    }

    public async Task UpdatePersonAsync(Guid id, UpdatePersonDto person)
    {
        var json = JsonSerializer.Serialize(person, _jsonOptions);
        var content = new StringContent(json, Encoding.UTF8, "application/json");
        var endpoints = new[] { $"/api/persons/{id}", $"/api/Person/{id}", $"/persons/{id}", $"/Person/{id}" };
        foreach (var url in endpoints)
        {
            _logger?.LogInformation("PUT {Url} body-length={Length}", url, json?.Length ?? 0);
            var response = await _httpClient.PutAsync(url, content);
            _logger?.LogInformation("PUT {Url} -> {StatusCode}", url, (int)response.StatusCode);
            if (response.IsSuccessStatusCode)
            {
                return;
            }
        }
        throw new Exception("All person update endpoints returned errors.");
    }

    public async Task DeletePersonAsync(Guid id)
    {
        var endpoints = new[] { $"/api/persons/{id}", $"/api/Person/{id}", $"/persons/{id}", $"/Person/{id}" };
        foreach (var url in endpoints)
        {
            _logger?.LogInformation("DELETE {Url}", url);
            var response = await _httpClient.DeleteAsync(url);
            _logger?.LogInformation("DELETE {Url} -> {StatusCode}", url, (int)response.StatusCode);
            if (response.IsSuccessStatusCode)
            {
                return;
            }
        }
        throw new Exception("All person delete endpoints returned errors.");
    }

    // Address operations
    public async Task<IEnumerable<AddressDto>> GetAddressesByPersonAsync(Guid personId)
    {
        // Prefer the route used by the Blazor app, keep fallbacks for resilience
        var endpoints = new[]
        {
            $"/api/address/person/{personId}",
            $"/api/persons/{personId}/addresses",
            $"/api/Person/{personId}/addresses",
            $"/persons/{personId}/addresses",
            $"/Person/{personId}/addresses"
        };
        foreach (var url in endpoints)
        {
            try
            {
                _logger?.LogInformation("GET {Url}", url);
                var response = await _httpClient.GetAsync(url);
                if (!response.IsSuccessStatusCode)
                {
                    _logger?.LogWarning("GET {Url} -> {StatusCode}", url, (int)response.StatusCode);
                    continue;
                }
                var json = await response.Content.ReadAsStringAsync();
                if (string.IsNullOrWhiteSpace(json)) return new List<AddressDto>();
                return JsonSerializer.Deserialize<IEnumerable<AddressDto>>(json, _jsonOptions) ?? new List<AddressDto>();
            }
            catch (Exception ex)
            {
                _logger?.LogWarning(ex, "GET {Url} failed, trying next endpoint", url);
                continue;
            }
        }
        return new List<AddressDto>();
    }

    public async Task<AddressDto?> GetAddressAsync(Guid id)
    {
        var endpoints = new[] { $"/api/addresses/{id}", $"/api/address/{id}" };
        foreach (var url in endpoints)
        {
            try
            {
                _logger?.LogInformation("GET {Url}", url);
                var response = await _httpClient.GetAsync(url);
                if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                    return null;
                if (!response.IsSuccessStatusCode)
                {
                    _logger?.LogWarning("GET {Url} -> {StatusCode}", url, (int)response.StatusCode);
                    continue;
                }
                var json = await response.Content.ReadAsStringAsync();
                if (string.IsNullOrWhiteSpace(json)) return null;
                return JsonSerializer.Deserialize<AddressDto>(json, _jsonOptions);
            }
            catch (Exception ex)
            {
                _logger?.LogWarning(ex, "GET {Url} failed, trying next endpoint", url);
                continue;
            }
        }
        return null;
    }

    public async Task<UnmaskedAddressDto?> GetUnmaskedAddressAsync(Guid id)
    {
        var url = $"/api/address/{id}/unmasked";
        _logger?.LogInformation("GET {Url}", url);
        var response = await _httpClient.GetAsync(url);
        if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
            return null;
        response.EnsureSuccessStatusCode();
        var json = await response.Content.ReadAsStringAsync();
        if (string.IsNullOrWhiteSpace(json)) return null;
        return JsonSerializer.Deserialize<UnmaskedAddressDto>(json, _jsonOptions);
    }

    public async Task<AddressDto> CreateAddressAsync(Guid personId, CreateAddressDto address)
    {
        var json = JsonSerializer.Serialize(address, _jsonOptions);
        var content = new StringContent(json, Encoding.UTF8, "application/json");
        var response = await _httpClient.PostAsync($"/api/persons/{personId}/addresses", content);
        response.EnsureSuccessStatusCode();
        var responseJson = await response.Content.ReadAsStringAsync();
        if (string.IsNullOrWhiteSpace(responseJson)) return new AddressDto();
        return JsonSerializer.Deserialize<AddressDto>(responseJson, _jsonOptions) ?? new AddressDto();
    }

    public async Task UpdateAddressAsync(Guid id, UpdateAddressDto address)
    {
        var json = JsonSerializer.Serialize(address, _jsonOptions);
        var content = new StringContent(json, Encoding.UTF8, "application/json");
        var response = await _httpClient.PutAsync($"/api/addresses/{id}", content);
        response.EnsureSuccessStatusCode();
    }

    public async Task DeleteAddressAsync(Guid id)
    {
        var response = await _httpClient.DeleteAsync($"/api/addresses/{id}");
        response.EnsureSuccessStatusCode();
    }

    // Credit Card operations
    public async Task<IEnumerable<CreditCardDto>> GetCreditCardsByPersonAsync(Guid personId)
    {
        var endpoints = new[] { $"/api/persons/{personId}/creditcards", $"/api/Person/{personId}/creditcards", $"/persons/{personId}/creditcards", $"/Person/{personId}/creditcards" };
        foreach (var url in endpoints)
        {
            try
            {
                _logger?.LogInformation("GET {Url}", url);
                var response = await _httpClient.GetAsync(url);
                if (!response.IsSuccessStatusCode)
                {
                    _logger?.LogWarning("GET {Url} -> {StatusCode}", url, (int)response.StatusCode);
                    continue;
                }
                var json = await response.Content.ReadAsStringAsync();
                if (string.IsNullOrWhiteSpace(json)) return new List<CreditCardDto>();
                return JsonSerializer.Deserialize<IEnumerable<CreditCardDto>>(json, _jsonOptions) ?? new List<CreditCardDto>();
            }
            catch (Exception ex)
            {
                _logger?.LogWarning(ex, "GET {Url} failed, trying next endpoint", url);
                continue;
            }
        }
        return new List<CreditCardDto>();
    }

    public async Task<CreditCardDto?> GetCreditCardAsync(Guid id)
    {
        var response = await _httpClient.GetAsync($"/api/creditcards/{id}");
        if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
            return null;
        response.EnsureSuccessStatusCode();
        var json = await response.Content.ReadAsStringAsync();
        if (string.IsNullOrWhiteSpace(json)) return null;
        return JsonSerializer.Deserialize<CreditCardDto>(json, _jsonOptions);
    }

    public async Task<CreditCardDto> CreateCreditCardAsync(Guid personId, CreateCreditCardDto creditCard)
    {
        var json = JsonSerializer.Serialize(creditCard, _jsonOptions);
        var content = new StringContent(json, Encoding.UTF8, "application/json");
        var response = await _httpClient.PostAsync($"/api/persons/{personId}/creditcards", content);
        response.EnsureSuccessStatusCode();
        var responseJson = await response.Content.ReadAsStringAsync();
        if (string.IsNullOrWhiteSpace(responseJson)) return new CreditCardDto();
        return JsonSerializer.Deserialize<CreditCardDto>(responseJson, _jsonOptions) ?? new CreditCardDto();
    }

    public async Task UpdateCreditCardAsync(Guid id, UpdateCreditCardDto creditCard)
    {
        var json = JsonSerializer.Serialize(creditCard, _jsonOptions);
        var content = new StringContent(json, Encoding.UTF8, "application/json");
        var response = await _httpClient.PutAsync($"/api/creditcards/{id}", content);
        response.EnsureSuccessStatusCode();
    }

    public async Task DeleteCreditCardAsync(Guid id)
    {
        var response = await _httpClient.DeleteAsync($"/api/creditcards/{id}");
        response.EnsureSuccessStatusCode();
    }

    // Health check
    public async Task<HealthDto> GetHealthAsync()
    {
        try
        {
            // Try different possible health endpoints
            var endpoints = new[] { "/api/health", "/health", "/api/Health", "/Health", "/" };
            
            foreach (var endpoint in endpoints)
            {
                try
                {
                    var response = await _httpClient.GetAsync(endpoint);
                    if (response.IsSuccessStatusCode)
                    {
                        var json = await response.Content.ReadAsStringAsync();
                        if (string.IsNullOrWhiteSpace(json)) return new HealthDto { Status = "OK", Timestamp = DateTime.UtcNow };
                        return JsonSerializer.Deserialize<HealthDto>(json, _jsonOptions) ?? new HealthDto { Status = "OK", Timestamp = DateTime.UtcNow };
                    }
                }
                catch
                {
                    // Try next endpoint
                    continue;
                }
            }
            
            // If no health endpoint works, return a basic health response
            return new HealthDto { Status = "Unknown", Timestamp = DateTime.UtcNow };
        }
        catch (HttpRequestException ex)
        {
            throw new Exception($"Health check failed: {ex.Message}", ex);
        }
        catch (TaskCanceledException ex)
        {
            throw new Exception($"Health check timeout: {ex.Message}", ex);
        }
    }
}
