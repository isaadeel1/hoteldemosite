namespace HotelBookingSystem.Core.Models;

public record CreateBookingRequest(
    string GuestName,
    string GuestEmail,
    int RoomId,
    DateTime CheckInDate,
    DateTime CheckOutDate
);
