using HotelBookingSystem.Core.DataLayer;
using HotelBookingSystem.Core.Models;

namespace HotelBookingSystem.Core.Services;

/// <summary>
/// UI business logic: delegates to data layer (API client); can add UI-side validation or rules here.
/// </summary>
public class BookingService : IBookingService
{
    private readonly IBookingDataAccess _dataAccess;

    public BookingService(IBookingDataAccess dataAccess) => _dataAccess = dataAccess;

    public Task<IReadOnlyList<RoomDto>> GetRoomsAsync(CancellationToken cancellationToken = default) =>
        _dataAccess.GetRoomsAsync(cancellationToken);

    public Task<RoomDto?> GetRoomByIdAsync(int id, CancellationToken cancellationToken = default) =>
        _dataAccess.GetRoomByIdAsync(id, cancellationToken);

    public Task<IReadOnlyList<BookingDto>> GetBookingsAsync(CancellationToken cancellationToken = default) =>
        _dataAccess.GetBookingsAsync(cancellationToken);

    public Task<BookingDto?> GetBookingByIdAsync(int id, CancellationToken cancellationToken = default) =>
        _dataAccess.GetBookingByIdAsync(id, cancellationToken);

    public Task<CreateBookingResult> CreateBookingAsync(CreateBookingRequest request, CancellationToken cancellationToken = default) =>
        _dataAccess.CreateBookingAsync(request, cancellationToken);
}
