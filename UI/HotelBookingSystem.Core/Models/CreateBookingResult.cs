namespace HotelBookingSystem.Core.Models;

public record CreateBookingResult(bool Success, BookingDto? Booking = null, string? ErrorMessage = null);
