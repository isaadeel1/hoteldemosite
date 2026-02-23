using HotelBookingSystemAPI.Core.DataLayer;
using HotelBookingSystemAPI.Core.DTOs;
using HotelBookingSystemAPI.Core.Models;

namespace HotelBookingSystemAPI.Core.Services;

public class BookingService : IBookingService
{
    private readonly IRoomRepository _roomRepository;
    private readonly IBookingRepository _bookingRepository;

    public BookingService(IRoomRepository roomRepository, IBookingRepository bookingRepository)
    {
        _roomRepository = roomRepository;
        _bookingRepository = bookingRepository;
    }

    public async Task<IReadOnlyList<BookingDto>> GetAllBookingsAsync(CancellationToken cancellationToken = default)
    {
        var bookings = await _bookingRepository.GetAllAsync(cancellationToken);
        return bookings.Select(MapToDto).ToList();
    }

    public async Task<BookingDto?> GetBookingByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var booking = await _bookingRepository.GetByIdAsync(id, cancellationToken);
        return booking is null ? null : MapToDto(booking);
    }

    public async Task<IReadOnlyList<RoomDto>> GetAllRoomsAsync(CancellationToken cancellationToken = default)
    {
        var rooms = await _roomRepository.GetAllAsync(cancellationToken);
        return rooms.Select(r => new RoomDto(r.Id, r.HotelId, r.Number, r.RoomType, r.PricePerNight, r.Hotel?.Name)).ToList();
    }

    public async Task<RoomDto?> GetRoomByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var room = await _roomRepository.GetByIdAsync(id, cancellationToken);
        return room is null ? null : new RoomDto(room.Id, room.HotelId, room.Number, room.RoomType, room.PricePerNight, room.Hotel?.Name);
    }

    public async Task<CreateBookingResult> CreateBookingAsync(CreateBookingRequest request, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(request.GuestName))
            return new CreateBookingResult(false, ErrorMessage: "Guest name is required.");
        if (string.IsNullOrWhiteSpace(request.GuestEmail))
            return new CreateBookingResult(false, ErrorMessage: "Guest email is required.");
        if (request.CheckOutDate <= request.CheckInDate)
            return new CreateBookingResult(false, ErrorMessage: "Check-out date must be after check-in date.");
        if (request.CheckInDate < DateTime.Today)
            return new CreateBookingResult(false, ErrorMessage: "Check-in date cannot be in the past.");

        var room = await _roomRepository.GetByIdAsync(request.RoomId, cancellationToken);
        if (room is null)
            return new CreateBookingResult(false, ErrorMessage: "Room not found.");

        var hasOverlap = await _bookingRepository.HasOverlappingBookingAsync(
            request.RoomId, request.CheckInDate, request.CheckOutDate, null, cancellationToken);
        if (hasOverlap)
            return new CreateBookingResult(false, ErrorMessage: "Room is not available for the selected dates.");

        var booking = new Booking
        {
            GuestName = request.GuestName.Trim(),
            GuestEmail = request.GuestEmail.Trim(),
            RoomId = request.RoomId,
            CheckInDate = request.CheckInDate.Date,
            CheckOutDate = request.CheckOutDate.Date
        };

        var created = await _bookingRepository.AddAsync(booking, cancellationToken);
        var dto = new BookingDto(
            created.Id, created.GuestName, created.GuestEmail,
            created.CheckInDate, created.CheckOutDate, created.RoomId,
            room.Number, room.Hotel?.Name, room.Hotel?.City);
        return new CreateBookingResult(true, dto);
    }

    private static BookingDto MapToDto(Booking b) =>
        new(b.Id, b.GuestName, b.GuestEmail, b.CheckInDate, b.CheckOutDate, b.RoomId,
            b.Room?.Number, b.Room?.Hotel?.Name, b.Room?.Hotel?.City);
}
