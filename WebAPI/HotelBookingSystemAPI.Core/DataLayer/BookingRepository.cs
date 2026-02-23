using HotelBookingSystemAPI.Core.Models;
using Microsoft.EntityFrameworkCore;

namespace HotelBookingSystemAPI.Core.DataLayer;

public class BookingRepository : IBookingRepository
{
    private readonly BookingDbContext _db;

    public BookingRepository(BookingDbContext db) => _db = db;

    public async Task<Booking?> GetByIdAsync(int id, CancellationToken cancellationToken = default) =>
        await _db.Bookings.Include(b => b.Room).ThenInclude(r => r!.Hotel).FirstOrDefaultAsync(b => b.Id == id, cancellationToken);

    public async Task<IReadOnlyList<Booking>> GetAllAsync(CancellationToken cancellationToken = default) =>
        await _db.Bookings.Include(b => b.Room).ThenInclude(r => r!.Hotel).OrderByDescending(b => b.CheckInDate).ToListAsync(cancellationToken);

    public async Task<bool> HasOverlappingBookingAsync(int roomId, DateTime checkIn, DateTime checkOut, int? excludeBookingId, CancellationToken cancellationToken = default)
    {
        var query = _db.Bookings.Where(b =>
            b.RoomId == roomId
            && b.CheckInDate < checkOut
            && b.CheckOutDate > checkIn);
        if (excludeBookingId.HasValue)
            query = query.Where(b => b.Id != excludeBookingId.Value);
        return await query.AnyAsync(cancellationToken);
    }

    public async Task<Booking> AddAsync(Booking booking, CancellationToken cancellationToken = default)
    {
        _db.Bookings.Add(booking);
        await _db.SaveChangesAsync(cancellationToken);
        return booking;
    }
}
