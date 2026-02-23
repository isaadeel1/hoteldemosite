using HotelBookingSystemAPI.Core.Models;
using Microsoft.EntityFrameworkCore;

namespace HotelBookingSystemAPI.Core.DataLayer;

public class RoomRepository : IRoomRepository
{
    private readonly BookingDbContext _db;

    public RoomRepository(BookingDbContext db) => _db = db;

    public async Task<IReadOnlyList<Room>> GetAllAsync(CancellationToken cancellationToken = default) =>
        await _db.Rooms.Include(r => r.Hotel).OrderBy(r => r.Hotel!.Name).ThenBy(r => r.Number).ToListAsync(cancellationToken);

    public async Task<Room?> GetByIdAsync(int id, CancellationToken cancellationToken = default) =>
        await _db.Rooms.Include(r => r.Hotel).FirstOrDefaultAsync(r => r.Id == id, cancellationToken);

    public async Task<IReadOnlyList<Room>> GetByHotelIdAsync(int hotelId, CancellationToken cancellationToken = default) =>
        await _db.Rooms.Include(r => r.Hotel)
            .Where(r => r.HotelId == hotelId)
            .OrderBy(r => r.Number)
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<Room>> GetAvailableRoomsAsync(int hotelId, DateTime checkIn, DateTime checkOut, CancellationToken cancellationToken = default)
    {
        var hotelRoomIds = await _db.Rooms.Where(r => r.HotelId == hotelId).Select(r => r.Id).ToListAsync(cancellationToken);
        if (hotelRoomIds.Count == 0)
            return new List<Room>();

        var checkInDate = checkIn.Date;
        var checkOutDate = checkOut.Date;
        var bookedRoomIds = await _db.Bookings
            .Where(b => hotelRoomIds.Contains(b.RoomId) && b.CheckInDate < checkOutDate && b.CheckOutDate > checkInDate)
            .Select(b => b.RoomId)
            .Distinct()
            .ToListAsync(cancellationToken);
        var availableIds = hotelRoomIds.Except(bookedRoomIds).ToList();
        if (availableIds.Count == 0)
            return new List<Room>();

        var rooms = await _db.Rooms.Include(r => r.Hotel)
            .Where(r => availableIds.Contains(r.Id))
            .ToListAsync(cancellationToken);
        return rooms.OrderBy(r => r.PricePerNight).ToList();
    }
}
