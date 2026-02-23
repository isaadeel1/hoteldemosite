namespace HotelBookingSystemAPI.Core.DTOs;

public record LoginResponse(string Token, string Email, IReadOnlyList<string> Roles, DateTime ExpiresAt);
