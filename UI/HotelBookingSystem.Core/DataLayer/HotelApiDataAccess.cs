using System.Net.Http.Json;
using HotelBookingSystem.Core.Models;

namespace HotelBookingSystem.Core.DataLayer;

public class HotelApiDataAccess : IHotelDataAccess
{
    private readonly HttpClient _http;
    private static readonly System.Text.Json.JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    public HotelApiDataAccess(HttpClient http) => _http = http;

    public async Task<IReadOnlyList<HotelSearchResultDto>> SearchHotelsAsync(string? city, DateTime? checkIn, DateTime? checkOut, CancellationToken cancellationToken = default)
    {
        var query = new List<string>();
        if (!string.IsNullOrWhiteSpace(city)) query.Add($"city={Uri.EscapeDataString(city.Trim())}");
        if (checkIn.HasValue) query.Add($"checkIn={checkIn.Value:yyyy-MM-dd}");
        if (checkOut.HasValue) query.Add($"checkOut={checkOut.Value:yyyy-MM-dd}");
        var path = "api/hotels" + (query.Count > 0 ? "?" + string.Join("&", query) : "");
        var list = await _http.GetFromJsonAsync<List<HotelSearchResultDto>>(path, JsonOptions, cancellationToken);
        return list ?? new List<HotelSearchResultDto>();
    }

    public async Task<HotelDto?> GetHotelByIdAsync(int id, CancellationToken cancellationToken = default) =>
        await _http.GetFromJsonAsync<HotelDto>($"api/hotels/{id}", JsonOptions, cancellationToken);

    public async Task<IReadOnlyList<RoomDto>> GetAvailableRoomsAsync(int hotelId, DateTime checkIn, DateTime checkOut, CancellationToken cancellationToken = default)
    {
        var path = $"api/hotels/{hotelId}/rooms?checkIn={checkIn:yyyy-MM-dd}&checkOut={checkOut:yyyy-MM-dd}";
        var list = await _http.GetFromJsonAsync<List<RoomDto>>(path, JsonOptions, cancellationToken);
        return list ?? new List<RoomDto>();
    }
}
