using HotelBookingSystemAPI.Core.Models;
using Microsoft.EntityFrameworkCore;

namespace HotelBookingSystemAPI.Core.DataLayer;

public class HotelRepository : IHotelRepository
{
    private readonly BookingDbContext _db;

    public HotelRepository(BookingDbContext db) => _db = db;

    public async Task<Hotel?> GetByIdAsync(int id, CancellationToken cancellationToken = default) =>
        await _db.Hotels.Include(h => h.Rooms).FirstOrDefaultAsync(h => h.Id == id, cancellationToken);

    public async Task<IReadOnlyList<Hotel>> GetAllAsync(CancellationToken cancellationToken = default) =>
        await _db.Hotels.Include(h => h.Rooms).OrderBy(h => h.City).ThenBy(h => h.Name).ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<Hotel>> SearchByCityAsync(string? city, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(city))
            return await GetAllAsync(cancellationToken);
        return await _db.Hotels.Include(h => h.Rooms)
            .Where(h => h.City.ToLower().Contains(city.Trim().ToLower()))
            .OrderBy(h => h.Name)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Hotel>> SearchByRegionAsync(string? region, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(region))
            return await GetAllAsync(cancellationToken);
        return await _db.Hotels.Include(h => h.Rooms)
            .Where(h => h.Region.ToLower().Contains(region.Trim().ToLower()))
            .OrderBy(h => h.City).ThenBy(h => h.Name)
            .ToListAsync(cancellationToken);
    }
}
