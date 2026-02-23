using HotelBookingSystem.Core.DataLayer;
using HotelBookingSystem.Core.Models;

namespace HotelBookingSystem.Core.Services;

public class HotelService : IHotelService
{
    private readonly IHotelDataAccess _dataAccess;

    public HotelService(IHotelDataAccess dataAccess) => _dataAccess = dataAccess;

    public Task<IReadOnlyList<HotelSearchResultDto>> SearchHotelsAsync(string? city, DateTime? checkIn, DateTime? checkOut, CancellationToken cancellationToken = default) =>
        _dataAccess.SearchHotelsAsync(city, checkIn, checkOut, cancellationToken);

    public Task<HotelDto?> GetHotelByIdAsync(int id, CancellationToken cancellationToken = default) =>
        _dataAccess.GetHotelByIdAsync(id, cancellationToken);

    public Task<IReadOnlyList<RoomDto>> GetAvailableRoomsAsync(int hotelId, DateTime checkIn, DateTime checkOut, CancellationToken cancellationToken = default) =>
        _dataAccess.GetAvailableRoomsAsync(hotelId, checkIn, checkOut, cancellationToken);
}
