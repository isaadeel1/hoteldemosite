using HotelBookingSystemAPI.Core.DTOs;

namespace HotelBookingSystemAPI.Core.Services;

public interface IBookingService
{
    Task<IReadOnlyList<BookingDto>> GetAllBookingsAsync(CancellationToken cancellationToken = default);
    Task<BookingDto?> GetBookingByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<RoomDto>> GetAllRoomsAsync(CancellationToken cancellationToken = default);
    Task<RoomDto?> GetRoomByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<CreateBookingResult> CreateBookingAsync(CreateBookingRequest request, CancellationToken cancellationToken = default);
}
