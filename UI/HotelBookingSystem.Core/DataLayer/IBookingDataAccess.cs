using HotelBookingSystem.Core.Models;

namespace HotelBookingSystem.Core.DataLayer;

/// <summary>
/// UI's data access layer: gets data by calling the Web API (no direct database access).
/// </summary>
public interface IBookingDataAccess
{
    Task<IReadOnlyList<RoomDto>> GetRoomsAsync(CancellationToken cancellationToken = default);
    Task<RoomDto?> GetRoomByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<BookingDto>> GetBookingsAsync(CancellationToken cancellationToken = default);
    Task<BookingDto?> GetBookingByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<CreateBookingResult> CreateBookingAsync(CreateBookingRequest request, CancellationToken cancellationToken = default);
}
