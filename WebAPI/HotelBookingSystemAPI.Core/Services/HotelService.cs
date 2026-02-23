using HotelBookingSystemAPI.Core.DataLayer;
using HotelBookingSystemAPI.Core.DTOs;
using HotelBookingSystemAPI.Core.Models;

namespace HotelBookingSystemAPI.Core.Services;

public class HotelService : IHotelService
{
    private readonly IHotelRepository _hotelRepository;
    private readonly IRoomRepository _roomRepository;

    public HotelService(IHotelRepository hotelRepository, IRoomRepository roomRepository)
    {
        _hotelRepository = hotelRepository;
        _roomRepository = roomRepository;
    }

    public async Task<IReadOnlyList<HotelSearchResultDto>> SearchHotelsAsync(string? city, DateTime? checkIn, DateTime? checkOut, CancellationToken cancellationToken = default)
    {
        var hotels = string.IsNullOrWhiteSpace(city)
            ? await _hotelRepository.GetAllAsync(cancellationToken)
            : await _hotelRepository.SearchByCityAsync(city.Trim(), cancellationToken);

        var results = new List<HotelSearchResultDto>();
        foreach (var hotel in hotels)
        {
            IReadOnlyList<Room> rooms;
            if (checkIn.HasValue && checkOut.HasValue && checkIn.Value < checkOut.Value)
                rooms = await _roomRepository.GetAvailableRoomsAsync(hotel.Id, checkIn.Value, checkOut.Value, cancellationToken);
            else
                rooms = await _roomRepository.GetByHotelIdAsync(hotel.Id, cancellationToken);

            if (rooms.Count == 0 && checkIn.HasValue && checkOut.HasValue)
                continue;

            var fromPrice = rooms.Count > 0 ? rooms.Min(r => r.PricePerNight) : 0;
            results.Add(new HotelSearchResultDto(hotel.Id, hotel.Name, hotel.City, hotel.Region, fromPrice, rooms.Count));
        }

        return results.OrderBy(h => h.FromPricePerNight).ToList();
    }

    public async Task<HotelDto?> GetHotelByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var hotel = await _hotelRepository.GetByIdAsync(id, cancellationToken);
        return hotel is null ? null : new HotelDto(hotel.Id, hotel.Name, hotel.City, hotel.Region, hotel.Postcode, hotel.Address);
    }

    public async Task<IReadOnlyList<RoomDto>> GetAvailableRoomsAsync(int hotelId, DateTime checkIn, DateTime checkOut, CancellationToken cancellationToken = default)
    {
        var rooms = await _roomRepository.GetAvailableRoomsAsync(hotelId, checkIn, checkOut, cancellationToken);
        return rooms.Select(r => new RoomDto(r.Id, r.HotelId, r.Number, r.RoomType, r.PricePerNight, r.Hotel?.Name)).ToList();
    }
}
