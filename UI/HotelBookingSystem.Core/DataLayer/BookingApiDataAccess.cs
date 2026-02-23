using System.Net.Http.Json;
using System.Text.Json;
using HotelBookingSystem.Core.Models;

namespace HotelBookingSystem.Core.DataLayer;

/// <summary>
/// Data access implementation: calls the Web API to get and submit data (no direct DB access).
/// </summary>
public class BookingApiDataAccess : IBookingDataAccess
{
    private readonly HttpClient _http;
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    public BookingApiDataAccess(HttpClient http) => _http = http;

    public async Task<IReadOnlyList<RoomDto>> GetRoomsAsync(CancellationToken cancellationToken = default)
    {
        var list = await _http.GetFromJsonAsync<List<RoomDto>>("api/rooms", JsonOptions, cancellationToken);
        return list ?? new List<RoomDto>();
    }

    public async Task<RoomDto?> GetRoomByIdAsync(int id, CancellationToken cancellationToken = default) =>
        await _http.GetFromJsonAsync<RoomDto>($"api/rooms/{id}", JsonOptions, cancellationToken);

    public async Task<IReadOnlyList<BookingDto>> GetBookingsAsync(CancellationToken cancellationToken = default)
    {
        var list = await _http.GetFromJsonAsync<List<BookingDto>>("api/bookings", JsonOptions, cancellationToken);
        return list ?? new List<BookingDto>();
    }

    public async Task<BookingDto?> GetBookingByIdAsync(int id, CancellationToken cancellationToken = default) =>
        await _http.GetFromJsonAsync<BookingDto>($"api/bookings/{id}", JsonOptions, cancellationToken);

    public async Task<CreateBookingResult> CreateBookingAsync(CreateBookingRequest request, CancellationToken cancellationToken = default)
    {
        var response = await _http.PostAsJsonAsync("api/bookings", request, cancellationToken);
        var content = await response.Content.ReadAsStringAsync(cancellationToken);
        if (response.IsSuccessStatusCode)
        {
            var booking = JsonSerializer.Deserialize<BookingDto>(content, JsonOptions);
            return new CreateBookingResult(true, booking);
        }
        var error = JsonSerializer.Deserialize<JsonElement>(content);
        var message = error.TryGetProperty("errorMessage", out var prop) ? prop.GetString() : "Booking failed.";
        return new CreateBookingResult(false, ErrorMessage: message);
    }
}
