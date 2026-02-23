namespace HotelBookingSystemAPI.Core.DTOs;

public record CreateBookingRequest(
    string GuestName,
    string GuestEmail,
    int RoomId,
    DateTime CheckInDate,
    DateTime CheckOutDate
);
