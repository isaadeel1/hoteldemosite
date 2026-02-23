using System.Net.Http.Json;
using System.Text.Json;
using HotelBookingSystem.Core.Models;

namespace HotelBookingSystem.Core.DataLayer;

public class AuthApiDataAccess : IAuthDataAccess
{
    private readonly HttpClient _http;
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    public AuthApiDataAccess(HttpClient http) => _http = http;

    public async Task<LoginResponse?> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default)
    {
        var response = await _http.PostAsJsonAsync("api/auth/login", request, cancellationToken);
        if (!response.IsSuccessStatusCode)
            return null;
        var content = await response.Content.ReadAsStringAsync(cancellationToken);
        return JsonSerializer.Deserialize<LoginResponse>(content, JsonOptions);
    }
}
