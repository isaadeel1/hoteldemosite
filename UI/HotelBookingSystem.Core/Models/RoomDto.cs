namespace HotelBookingSystem.Core.Models;

public record RoomDto(int Id, int HotelId, string Number, string RoomType, decimal PricePerNight, string? HotelName = null);
