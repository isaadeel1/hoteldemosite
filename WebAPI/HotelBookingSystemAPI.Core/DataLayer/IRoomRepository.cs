using HotelBookingSystemAPI.Core.Models;

namespace HotelBookingSystemAPI.Core.DataLayer;

public interface IRoomRepository
{
    Task<IReadOnlyList<Room>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<Room?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Room>> GetByHotelIdAsync(int hotelId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Room>> GetAvailableRoomsAsync(int hotelId, DateTime checkIn, DateTime checkOut, CancellationToken cancellationToken = default);
}
