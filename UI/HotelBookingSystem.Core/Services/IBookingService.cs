using HotelBookingSystem.Core.Models;

namespace HotelBookingSystem.Core.Services;

/// <summary>
/// UI's business logic: orchestrates use cases using the data layer (which calls the API).
/// </summary>
public interface IBookingService
{
    Task<IReadOnlyList<RoomDto>> GetRoomsAsync(CancellationToken cancellationToken = default);
    Task<RoomDto?> GetRoomByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<BookingDto>> GetBookingsAsync(CancellationToken cancellationToken = default);
    Task<BookingDto?> GetBookingByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<CreateBookingResult> CreateBookingAsync(CreateBookingRequest request, CancellationToken cancellationToken = default);
}
