namespace HotelBookingSystemAPI.Core.DTOs;

public record CreateBookingResult(bool Success, BookingDto? Booking = null, string? ErrorMessage = null);
