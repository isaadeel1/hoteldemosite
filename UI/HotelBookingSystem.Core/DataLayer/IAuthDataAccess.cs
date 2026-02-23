using HotelBookingSystem.Core.Models;

namespace HotelBookingSystem.Core.DataLayer;

public interface IAuthDataAccess
{
    Task<LoginResponse?> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default);
}
