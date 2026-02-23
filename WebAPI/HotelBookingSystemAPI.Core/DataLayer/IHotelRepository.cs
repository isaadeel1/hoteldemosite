using HotelBookingSystemAPI.Core.Models;

namespace HotelBookingSystemAPI.Core.DataLayer;

public interface IHotelRepository
{
    Task<Hotel?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Hotel>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Hotel>> SearchByCityAsync(string? city, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Hotel>> SearchByRegionAsync(string? region, CancellationToken cancellationToken = default);
}
