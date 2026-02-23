using HotelBookingSystem.Core.Models;

namespace HotelBookingSystem.Core.DataLayer;

public interface IHotelDataAccess
{
    Task<IReadOnlyList<HotelSearchResultDto>> SearchHotelsAsync(string? city, DateTime? checkIn, DateTime? checkOut, CancellationToken cancellationToken = default);
    Task<HotelDto?> GetHotelByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<RoomDto>> GetAvailableRoomsAsync(int hotelId, DateTime checkIn, DateTime checkOut, CancellationToken cancellationToken = default);
}
