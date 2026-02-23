namespace HotelBookingSystemAPI.Core.DTOs;

public record HotelDto(int Id, string Name, string City, string Region, string? Postcode, string? Address);
