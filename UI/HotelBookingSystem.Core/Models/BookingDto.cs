namespace HotelBookingSystem.Core.Models;

public record BookingDto(
    int Id,
    string GuestName,
    string GuestEmail,
    DateTime CheckInDate,
    DateTime CheckOutDate,
    int RoomId,
    string? RoomNumber = null,
    string? HotelName = null,
    string? City = null
);
