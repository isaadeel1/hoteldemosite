namespace HotelBookingSystemAPI.Core.DTOs;

public record RoomDto(int Id, int HotelId, string Number, string RoomType, decimal PricePerNight, string? HotelName = null);
